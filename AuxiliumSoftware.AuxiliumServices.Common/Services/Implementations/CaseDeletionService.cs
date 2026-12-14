using AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels;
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
        private readonly ILogger<CaseDeletionService> _logger;

        public CaseDeletionService(
            AuxiliumDbContext db,
            IFileDocumentService fileService,
            ILogger<CaseDeletionService> logger
        )
        {
            _db = db;
            _fileService = fileService;
            _logger = logger;
        }





        #region ========================= DELETE =========================
        public async Task<CaseDeletionResultDTO> DeleteAsync(
            Guid caseId,
            string justification,
            Guid actorUserId,
            CancellationToken ct = default
        )
        {
            string reason = justification?.Trim() ?? string.Empty;
            if (reason.Length == 0)
            {
                throw new CaseDeletionRejectedException(
                    CaseDeletionRejectionReasonEnum.Invalid,
                    "A reason is needed to delete a case."
                );
            }

            IExecutionStrategy strategy = _db.Database.CreateExecutionStrategy();

            (LogCaseDeletionEventEntityModel deletionEvent, List<Guid> fileIds) = await strategy.ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(ct);

                var target = await _db.Cases
                    .AsNoTracking()
                    .Where(c => c.Id == caseId)
                    .Select(c => new { c.Id, c.MergedIntoCaseId })
                    .FirstOrDefaultAsync(ct)
                    ?? throw new CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum.NotFound, "Case not found");

                if (target.MergedIntoCaseId is Guid survivorCaseId)
                {
                    throw new CaseDeletionRejectedException(
                        CaseDeletionRejectionReasonEnum.Invalid,
                        $"This case was merged into case {survivorCaseId}, which holds all of its data now. Delete that case instead."
                    );
                }

                List<Guid> family = await LoadCaseAndTombstoneIdsAsync(caseId, ct);


                // counted up front, since the cascades don't report what they removed
                List<Guid> caseFileIds = await _db.CaseFiles.Where(f => family.Contains(f.CaseId)).Select(f => f.Id).ToListAsync(ct);

                int messages = await _db.CaseMessages.CountAsync(m => family.Contains(m.CaseId), ct);
                int todos = await _db.CaseTodos.CountAsync(t => family.Contains(t.CaseId), ct);
                int timelineEntries = await _db.CaseTimelineEntries.CountAsync(t => family.Contains(t.CaseId), ct);
                int additionalProperties = await _db.CaseAdditionalProperties.CountAsync(p => family.Contains(p.CaseId), ct);
                int clients = await _db.CaseClients.CountAsync(c => family.Contains(c.CaseId), ct);
                int workers = await _db.CaseWorkers.CountAsync(w => family.Contains(w.CaseId), ct);
                int calendarEvents = await _db.CalendarEvents.CountAsync(e => e.CaseId != null && family.Contains(e.CaseId.Value), ct);


                // merge history first: its case foreign keys are RESTRICT (row changes cascade from the event)
                await _db.Log_CaseMergeEvents
                    .Where(e => family.Contains(e.SurvivorCaseId) || family.Contains(e.TombstoneCaseId))
                    .ExecuteDeleteAsync(ct);

                // unhook the tombstones from the survivor (also RESTRICT) so the whole family can go in one statement
                await _db.Cases
                    .Where(c => family.Contains(c.Id) && c.MergedIntoCaseId != null)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.MergedIntoCaseId, (Guid?)null), ct);

                await _db.Cases
                    .Where(c => family.Contains(c.Id))
                    .ExecuteDeleteAsync(ct);


                DateTime now = DateTime.UtcNow;
                LogCaseDeletionEventEntityModel logEntry = new()
                {
                    Id = UUIDUtilities.GenerateV5(DatabaseObjectTypeEnum.Log_CaseDeletion_EventEntry),
                    CreatedAtUtc = now,
                    CreatedByUserId = actorUserId,
                    DeletedCaseId = caseId,
                    Justification = reason,
                    MergedCasesDeleted = family.Count - 1,
                    FilesDeleted = caseFileIds.Count,
                    MessagesDeleted = messages,
                    TodosDeleted = todos,
                    TimelineEntriesDeleted = timelineEntries,
                    AdditionalPropertiesDeleted = additionalProperties,
                    ClientsUnassigned = clients,
                    WorkersUnassigned = workers,
                    CalendarEventsUnlinked = calendarEvents,
                };
                _db.Log_CaseDeletionEvents.Add(logEntry);

                await _db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return (logEntry, caseFileIds);
            });


            int fileContentsNotRemoved = fileIds.Count(fileId => !_fileService.DeleteStoredCaseFileContent(fileId));

            _logger.LogWarning(
                "Case {CaseId} permanently deleted by {ActorUserId} (deletion event {DeletionEventId}): {MergedCasesDeleted} merged cases, {FilesDeleted} files, {MessagesDeleted} messages, {TodosDeleted} todos, {TimelineEntriesDeleted} timeline entries, {AdditionalPropertiesDeleted} additional properties, {CalendarEventsUnlinked} calendar events unlinked, {FileContentsNotRemoved} stored files not removed",
                caseId,
                actorUserId,
                deletionEvent.Id,
                deletionEvent.MergedCasesDeleted,
                deletionEvent.FilesDeleted,
                deletionEvent.MessagesDeleted,
                deletionEvent.TodosDeleted,
                deletionEvent.TimelineEntriesDeleted,
                deletionEvent.AdditionalPropertiesDeleted,
                deletionEvent.CalendarEventsUnlinked,
                fileContentsNotRemoved
            );

            return new CaseDeletionResultDTO
            {
                DeletionEventId = deletionEvent.Id,
                CaseId = caseId,
                MergedCasesDeleted = deletionEvent.MergedCasesDeleted,
                FilesDeleted = deletionEvent.FilesDeleted,
                MessagesDeleted = deletionEvent.MessagesDeleted,
                TodosDeleted = deletionEvent.TodosDeleted,
                TimelineEntriesDeleted = deletionEvent.TimelineEntriesDeleted,
                AdditionalPropertiesDeleted = deletionEvent.AdditionalPropertiesDeleted,
                ClientsUnassigned = deletionEvent.ClientsUnassigned,
                WorkersUnassigned = deletionEvent.WorkersUnassigned,
                CalendarEventsUnlinked = deletionEvent.CalendarEventsUnlinked,
                FileContentsNotRemoved = fileContentsNotRemoved,
            };
        }
        #endregion





        #region ========================= HELPERS =========================
        private async Task<List<Guid>> LoadCaseAndTombstoneIdsAsync(Guid caseId, CancellationToken ct)
        {
            List<Guid> family = [caseId];
            List<Guid> frontier = [caseId];

            while (frontier.Count > 0)
            {
                List<Guid> tombstones = await _db.Cases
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
