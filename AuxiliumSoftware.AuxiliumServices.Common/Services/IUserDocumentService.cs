using AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators;

namespace AuxiliumSoftware.AuxiliumServices.Common.Services
{
    public interface IUserDocumentService
    {
        Task<UserEntityModel?> GetDocumentAsync(
            Guid userId
        );
        Task SaveDocumentAsync(
            UserEntityModel userDoc
        );





        Task<List<UserAdditionalPropertyEntityModel>> GetAdditionalPropertiesAsync(Guid userId);
        Task<Guid> SaveAdditionalPropertyAsync(
            UserEntityModel currentUser,
            Guid userId,
            Guid? groupId,
            string additionalPropertyDisplayName,
            string additionalPropertyContent,
            string contentType
        );
        Task<List<Guid>> AddAdditionalPropertiesAsync(
            UserEntityModel currentUser,
            Guid userId,
            IReadOnlyCollection<AdditionalPropertyBatchItemDTO> items,
            CancellationToken ct = default
        );
        Task UpdateAdditionalPropertyAsync(
            Guid userId,
            Guid additionalPropertyId,
            string content,
            string contentType,
            Guid actorUserId
        );
        Task MoveAdditionalPropertyToGroupAsync(
            Guid userId,
            Guid additionalPropertyId,
            Guid? newGroupId,
            Guid actorUserId
        );
        Task DeleteAdditionalPropertyAsync(
            Guid userId,
            Guid additionalPropertyId,
            Guid actorUserId
        );





        bool CheckUserAccess(
            Guid userId,
            UserEntityModel currentUser
        );





        Task WriteToAuditLog(
            Guid actorUserId,
            Guid targetUserId, AuditLogActionTypeEnum actionType,
            UserEntityTypeEnum entityType, Guid? entityId = null,
            string? propertyName = null, string? oldValue = null, string? newValue = null,
            CancellationToken ct = default
        );
    }
}
