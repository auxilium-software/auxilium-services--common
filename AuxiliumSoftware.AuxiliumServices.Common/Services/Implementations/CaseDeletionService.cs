using AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators;
using AuxiliumSoftware.AuxiliumServices.Common.Enumerators;
using AuxiliumSoftware.AuxiliumServices.Common.Exceptions;
using AuxiliumSoftware.AuxiliumServices.Common.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace AuxiliumSoftware.AuxiliumServices.Common.Services.Implementations
{
    public class CaseDeletionService : ICaseDeletionService
    {
        private readonly AuxiliumDbContext _db;
        private readonly IFileDocumentService _fileService;
        private readonly ISystemSettingsService _systemSettings;
        private readonly ILogger<CaseDeletionService> _logger;

        public CaseDeletionService(
            AuxiliumDbContext db,
            IFileDocumentService fileService,
            ISystemSettingsService systemSettings,
            ILogger<CaseDeletionService> logger
        )
        {
            _db = db;
            _fileService = fileService;
            _systemSettings = systemSettings;
            _logger = logger;
        }

        private IQueryable<CaseEntityModel> AllCases => _db.Cases.IgnoreQueryFilters();





        #region ========================= SCHEDULE =========================
        public async Task<CaseDeletionRequestDTO> ScheduleAsync(
            Guid caseId,
            string justification,
            Guid actorUserId,
            CancellationToken ct = default
        )
        {
            string reason = RequireJustification(justification);

            int graceDays = Math.Max(0, await _systemSettings.GetIntAsync(SystemSettingKeyEnum.Policies_DataRetention_CaseDeletionGracePeriodInDays, ct));

            IExecutionStrategy strategy = _db.Database.CreateExecutionStrategy();
            CaseDeletionRequestDTO request = await strategy.ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(ct);

                var target = await LoadTargetAsync(caseId, ct);
                if (target.DeletionRequestedAtUtc != null)
                {
                    throw new CaseDeletionRejectedException(
                        CaseDeletionRejectionReasonEnum.Conflict,
                        $"This case is already due to be deleted on {target.DeletionScheduledForUtc:u}."
                    );
                }

                DateTime now = DateTime.UtcNow;
                DateTime scheduledFor = now.AddDays(graceDays);

                int marked = await AllCases
                    .Where(c => c.Id == caseId && c.DeletionRequestedAtUtc == null)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(c => c.DeletionRequestedAtUtc, now)
                        .SetProperty(c => c.DeletionRequestedByUserId, actorUserId)
                        .SetProperty(c => c.DeletionScheduledForUtc, scheduledFor), ct);
                if (marked == 0)
                {
                    throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.Conflict, "This case is already due to be deleted.");
                }

                _db.Log_CaseDeletionEvents.Add(NewEvent(caseId, CaseDeletionEventTypeEnum.Requested, actorUserId, now, entry =>
                {
                    entry.Justification = reason;
                    entry.ScheduledForUtc = scheduledFor;
                }));

                await _db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return new CaseDeletionRequestDTO
                {
                    CaseId = caseId,
                    Title = target.Title,
                    CustomReference = target.CustomReference,
                    RequestedAtUtc = now,
                    RequestedByUserId = actorUserId,
                    ScheduledForUtc = scheduledFor,
                    Justification = reason,
                };
            });

            _logger.LogWarning(
                "Case {CaseId} marked for deletion by {ActorUserId}, due {ScheduledForUtc:u}",
                caseId, actorUserId, request.ScheduledForUtc
            );

            return request;
        }
        #endregion





        #region ========================= CANCEL =========================
        public async Task CancelAsync(
            Guid caseId,
            Guid actorUserId,
            CancellationToken ct = default
        )
        {
            IExecutionStrategy strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(ct);

                var target = await LoadTargetAsync(caseId, ct);
                if (target.DeletionRequestedAtUtc == null)
                {
                    throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.Conflict, "This case isn't due to be deleted.");
                }

                int restored = await AllCases
                    .Where(c => c.Id == caseId && c.DeletionRequestedAtUtc != null)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(c => c.DeletionRequestedAtUtc, (DateTime?)null)
                        .SetProperty(c => c.DeletionRequestedByUserId, (Guid?)null)
                        .SetProperty(c => c.DeletionScheduledForUtc, (DateTime?)null), ct);
                if (restored == 0)
                {
                    throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.Conflict, "This case isn't due to be deleted.");
                }

                _db.Log_CaseDeletionEvents.Add(NewEvent(caseId, CaseDeletionEventTypeEnum.Cancelled, actorUserId, DateTime.UtcNow));

                await _db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            });

            _logger.LogWarning("Case {CaseId} restored by {ActorUserId}; it will no longer be deleted", caseId, actorUserId);
        }
        #endregion





        #region ========================= DELETE =========================
        public async Task<CaseDeletionResultDTO> DeleteNowAsync(
            Guid caseId,
            string? justification,
            Guid actorUserId,
            CancellationToken ct = default
        )
        {
            string? reason = string.IsNullOrWhiteSpace(justification) ? null : justification.Trim();
            return await DeletePermanentlyAsync(caseId, actorUserId, reason, requireExistingRequest: false, ct);
        }

        public async Task<List<CaseDeletionResultDTO>> ExecuteDueAsync(
            DateTime nowUtc,
            CancellationToken ct = default
        )
        {
            List<Guid> dueCaseIds = await AllCases
                .AsNoTracking()
                .Where(c => c.DeletionRequestedAtUtc != null && c.DeletionScheduledForUtc != null && c.DeletionScheduledForUtc <= nowUtc)
                .OrderBy(c => c.DeletionScheduledForUtc)
                .Select(c => c.Id)
                .ToListAsync(ct);

            List<CaseDeletionResultDTO> results = [];
            foreach (Guid caseId in dueCaseIds)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    results.Add(await DeletePermanentlyAsync(caseId, actorUserId: null, newJustification: null, requireExistingRequest: true, ct));
                }
                catch (CaseDeletionRejectedException ex)
                {
                    _logger.LogInformation("Skipped scheduled deletion of case {CaseId}: {Reason}", caseId, ex.Message);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Scheduled deletion of case {CaseId} failed; it will be retried on the next run", caseId);
                }
            }

            return results;
        }

        private async Task<CaseDeletionResultDTO> DeletePermanentlyAsync(
            Guid caseId,
            Guid? actorUserId,
            string? newJustification,
            bool requireExistingRequest,
            CancellationToken ct
        )
        {
            IExecutionStrategy strategy = _db.Database.CreateExecutionStrategy();

            (LogCaseDeletionEventEntityModel deletionEvent, List<Guid> fileIds) = await strategy.ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(ct);

                var target = await LoadTargetAsync(caseId, ct);
                DateTime now = DateTime.UtcNow;

                if (target.DeletionRequestedAtUtc == null)
                {
                    if (requireExistingRequest)
                    {
                        throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.Conflict, "This case isn't due to be deleted.");
                    }
                    if (newJustification == null)
                    {
                        throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.Invalid, "A reason is needed to delete a case.");
                    }

                    _db.Log_CaseDeletionEvents.Add(NewEvent(caseId, CaseDeletionEventTypeEnum.Requested, actorUserId, now, entry =>
                    {
                        entry.Justification = newJustification;
                        entry.ScheduledForUtc = now;
                    }));
                }

                List<Guid> family = await LoadCaseAndTombstoneIdsAsync(caseId, ct);


                // counted up front, since the cascades don't report what they removed
                List<Guid> caseFileIds = await _db.CaseFiles.IgnoreQueryFilters().Where(f => family.Contains(f.CaseId)).Select(f => f.Id).ToListAsync(ct);

                int messages = await _db.CaseMessages.IgnoreQueryFilters().CountAsync(m => family.Contains(m.CaseId), ct);
                int todos = await _db.CaseTodos.IgnoreQueryFilters().CountAsync(t => family.Contains(t.CaseId), ct);
                int timelineEntries = await _db.CaseTimelineEntries.IgnoreQueryFilters().CountAsync(t => family.Contains(t.CaseId), ct);
                int additionalProperties = await _db.CaseAdditionalProperties.IgnoreQueryFilters().CountAsync(p => family.Contains(p.CaseId), ct);
                int clients = await _db.CaseClients.IgnoreQueryFilters().CountAsync(c => family.Contains(c.CaseId), ct);
                int workers = await _db.CaseWorkers.IgnoreQueryFilters().CountAsync(w => family.Contains(w.CaseId), ct);
                int calendarEvents = await _db.CalendarEvents.IgnoreQueryFilters().CountAsync(e => e.CaseId != null && family.Contains(e.CaseId.Value), ct);


                await _db.CalendarEvents.IgnoreQueryFilters()
                    .Where(e => e.CaseId != null && family.Contains(e.CaseId.Value))
                    .ExecuteDeleteAsync(ct);

                await _db.Log_CaseMergeEvents.IgnoreQueryFilters()
                    .Where(e => family.Contains(e.SurvivorCaseId) || family.Contains(e.TombstoneCaseId))
                    .ExecuteDeleteAsync(ct);

                // unhook the tombstones from the survivor (also RESTRICT) so the whole family can go in one statement
                await AllCases
                    .Where(c => family.Contains(c.Id) && c.MergedIntoCaseId != null)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.MergedIntoCaseId, (Guid?)null), ct);

                int casesDeleted = await AllCases
                    .Where(c => family.Contains(c.Id))
                    .ExecuteDeleteAsync(ct);
                if (casesDeleted == 0)
                {
                    // would mean the filter crept back in; never log a deletion that didn't happen
                    throw new InvalidOperationException($"Deleting case {caseId} removed no rows.");
                }


                LogCaseDeletionEventEntityModel completed = NewEvent(caseId, CaseDeletionEventTypeEnum.Completed, actorUserId, now, entry =>
                {
                    entry.MergedCasesDeleted = family.Count - 1;
                    entry.FilesDeleted = caseFileIds.Count;
                    entry.MessagesDeleted = messages;
                    entry.TodosDeleted = todos;
                    entry.TimelineEntriesDeleted = timelineEntries;
                    entry.AdditionalPropertiesDeleted = additionalProperties;
                    entry.ClientsUnassigned = clients;
                    entry.WorkersUnassigned = workers;
                    entry.CalendarEventsDeleted = calendarEvents;
                });
                _db.Log_CaseDeletionEvents.Add(completed);

                await _db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return (completed, caseFileIds);
            });


            int fileContentsNotRemoved = fileIds.Count(fileId => !_fileService.DeleteStoredCaseFileContent(fileId));

            _logger.LogWarning(
                "Case {CaseId} permanently deleted by {Actor} (deletion event {DeletionEventId}): {MergedCasesDeleted} merged cases, {FilesDeleted} files, {MessagesDeleted} messages, {TodosDeleted} todos, {TimelineEntriesDeleted} timeline entries, {AdditionalPropertiesDeleted} additional properties, {CalendarEventsDeleted} calendar events, {FileContentsNotRemoved} stored files not removed",
                caseId,
                actorUserId?.ToString() ?? "the task runner (grace period ended)",
                deletionEvent.Id,
                deletionEvent.MergedCasesDeleted,
                deletionEvent.FilesDeleted,
                deletionEvent.MessagesDeleted,
                deletionEvent.TodosDeleted,
                deletionEvent.TimelineEntriesDeleted,
                deletionEvent.AdditionalPropertiesDeleted,
                deletionEvent.CalendarEventsDeleted,
                fileContentsNotRemoved
            );

            return new CaseDeletionResultDTO
            {
                DeletionEventId = deletionEvent.Id,
                CaseId = caseId,
                MergedCasesDeleted = deletionEvent.MergedCasesDeleted ?? 0,
                FilesDeleted = deletionEvent.FilesDeleted ?? 0,
                MessagesDeleted = deletionEvent.MessagesDeleted ?? 0,
                TodosDeleted = deletionEvent.TodosDeleted ?? 0,
                TimelineEntriesDeleted = deletionEvent.TimelineEntriesDeleted ?? 0,
                AdditionalPropertiesDeleted = deletionEvent.AdditionalPropertiesDeleted ?? 0,
                ClientsUnassigned = deletionEvent.ClientsUnassigned ?? 0,
                WorkersUnassigned = deletionEvent.WorkersUnassigned ?? 0,
                CalendarEventsDeleted = deletionEvent.CalendarEventsDeleted ?? 0,
                FileContentsNotRemoved = fileContentsNotRemoved,
            };
        }
        #endregion





        #region ========================= READ =========================
        public async Task<CaseDeletionRequestDTO?> GetPendingAsync(Guid caseId, CancellationToken ct = default)
        {
            return (await LoadPendingAsync(caseId, ct)).FirstOrDefault();
        }

        public async Task<List<CaseDeletionRequestDTO>> ListPendingAsync(CancellationToken ct = default)
        {
            return await LoadPendingAsync(caseId: null, ct);
        }

        private async Task<List<CaseDeletionRequestDTO>> LoadPendingAsync(Guid? caseId, CancellationToken ct)
        {
            var pending = await AllCases
                .AsNoTracking()
                .Where(c => c.DeletionRequestedAtUtc != null && (caseId == null || c.Id == caseId))
                .OrderBy(c => c.DeletionScheduledForUtc)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.CustomReference,
                    RequestedAtUtc = c.DeletionRequestedAtUtc!.Value,
                    c.DeletionRequestedByUserId,
                    ScheduledForUtc = c.DeletionScheduledForUtc!.Value,
                })
                .ToListAsync(ct);

            List<Guid> ids = pending.Select(p => p.Id).ToList();

            var requests = await _db.Log_CaseDeletionEvents
                .AsNoTracking()
                .Where(e => ids.Contains(e.CaseId) && e.EventType == CaseDeletionEventTypeEnum.Requested)
                .Select(e => new { e.CaseId, e.CreatedAtUtc, e.Justification })
                .ToListAsync(ct);
            Dictionary<Guid, string?> reasons = requests
                .GroupBy(e => e.CaseId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(e => e.CreatedAtUtc).First().Justification);

            return pending.Select(p => new CaseDeletionRequestDTO
            {
                CaseId = p.Id,
                Title = p.Title,
                CustomReference = p.CustomReference,
                RequestedAtUtc = p.RequestedAtUtc,
                RequestedByUserId = p.DeletionRequestedByUserId,
                ScheduledForUtc = p.ScheduledForUtc,
                Justification = reasons.GetValueOrDefault(p.Id),
            }).ToList();
        }
        #endregion





        #region ========================= HELPERS =========================
        private static string RequireJustification(string? justification)
        {
            string reason = justification?.Trim() ?? string.Empty;
            if (reason.Length == 0)
            {
                throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.Invalid, "A reason is needed to delete a case.");
            }
            return reason;
        }

        private sealed record DeletionTarget(
            Guid Id,
            string Title,
            string? CustomReference,
            Guid? MergedIntoCaseId,
            DateTime? DeletionRequestedAtUtc,
            DateTime? DeletionScheduledForUtc
        );

        private async Task<DeletionTarget> LoadTargetAsync(Guid caseId, CancellationToken ct)
        {
            DeletionTarget target = await AllCases
                .AsNoTracking()
                .Where(c => c.Id == caseId)
                .Select(c => new DeletionTarget(c.Id, c.Title, c.CustomReference, c.MergedIntoCaseId, c.DeletionRequestedAtUtc, c.DeletionScheduledForUtc))
                .FirstOrDefaultAsync(ct)
                ?? throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.NotFound, "Case not found");

            if (target.MergedIntoCaseId is Guid survivorCaseId)
            {
                throw new CaseDeletionRejectedException(
                    CaseDeletionRejectionReasonEnum.Invalid,
                    $"This case was merged into case {survivorCaseId}, which holds all of its data now. Delete that case instead."
                );
            }

            return target;
        }

        private static LogCaseDeletionEventEntityModel NewEvent(
            Guid caseId,
            CaseDeletionEventTypeEnum eventType,
            Guid? actorUserId,
            DateTime now,
            Action<LogCaseDeletionEventEntityModel>? fill = null
        )
        {
            LogCaseDeletionEventEntityModel entry = new()
            {
                Id = UUIDUtilities.GenerateV5(DatabaseObjectTypeEnum.Log_CaseDeletion_EventEntry),
                CreatedAtUtc = now,
                CreatedByUserId = actorUserId,
                CaseId = caseId,
                EventType = eventType,
            };
            fill?.Invoke(entry);
            return entry;
        }

        private async Task<List<Guid>> LoadCaseAndTombstoneIdsAsync(Guid caseId, CancellationToken ct)
        {
            List<Guid> family = [caseId];
            List<Guid> frontier = [caseId];

            while (frontier.Count > 0)
            {
                List<Guid> tombstones = await AllCases
                    .AsNoTracking()
                    .Where(c => c.MergedIntoCaseId != null && frontier.Contains(c.MergedIntoCaseId.Value) && !family.Contains(c.Id))
                    .Select(c => c.Id)
                    .ToListAsync(ct);

                family.AddRange(tombstones);
                frontier = tombstones;
            }

            return family;
        }
        #endregion
    }
}
