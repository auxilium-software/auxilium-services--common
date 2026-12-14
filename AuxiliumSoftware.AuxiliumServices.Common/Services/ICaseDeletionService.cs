using AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects;

namespace AuxiliumSoftware.AuxiliumServices.Common.Services
{
    public interface ICaseDeletionService
    {
        Task<CaseDeletionResultDTO> DeleteAsync(
            Guid caseId,
            string justification,
            Guid actorUserId,
            CancellationToken ct = default
        );
    }
}
