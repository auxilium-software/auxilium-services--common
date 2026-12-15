using AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects;
﻿using AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects;

namespace AuxiliumSoftware.AuxiliumServices.Common.Services
{
    public interface ICaseDeletionService
    {
        Task<CaseDeletionRequestDTO> ScheduleAsync(
            Guid caseId,
            string justification,
            Guid actorUserId,
            CancellationToken ct = default
        );
        Task CancelAsync(
            Guid caseId,
            Guid actorUserId,
            CancellationToken ct = default
        );

        Task<CaseDeletionResultDTO> DeleteNowAsync(
            Guid caseId,
            string? justification,
            Guid actorUserId,
            CancellationToken ct = default
        );

        Task<List<CaseDeletionResultDTO>> ExecuteDueAsync(
            DateTime nowUtc,
            CancellationToken ct = default
        );

        Task<CaseDeletionRequestDTO?> GetPendingAsync(
            Guid caseId,
            CancellationToken ct = default
        );

        Task<List<CaseDeletionRequestDTO>> ListPendingAsync(
            CancellationToken ct = default
        );
    }
}
