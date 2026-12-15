using AuxiliumSoftware.AuxiliumServices.Common.Attributes;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Abstractions;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators;
using AuxiliumSoftware.AuxiliumServices.Common.Enumerators;
using System.ComponentModel.DataAnnotations;

namespace AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels
{
    public class CaseEntityModel : MutableEntityModelBase, IConcurrencyStamped
    {
        /// <summary>
        /// A custom reference for the Case, used for external references to the Case.
        /// This is not a unique identifier, but can be used as one if desired.
        /// </summary>
        [DataMergeResolvableAttribute]
        public string? CustomReference { get; set; }
        /// <summary>
        /// The title of the Case.
        /// </summary>
        [DataMergeResolvableAttribute]
        public required string Title { get; set; }
        /// <summary>
        /// A description of the Case.
        /// </summary>
        [DataMergeResolvableAttribute(allowCombine: true)]
        public required string Description { get; set; }
        /// <summary>
        /// The Sensitivity Level of the Case.
        /// </summary>
        /// <remarks>
        /// Defaults to the more restrictive of the two on merge, so merging can't downgrade a case's sensitivity.
        /// </remarks>
        [DataMergeResolvableAttribute(DataMergeFieldDefaultEnum.PreferHigherValue)]
        public required CaseSensitivityEnum Sensitivity { get; set; }
        /// <summary>
        /// The current Status of the Case.
        /// </summary>
        [DataMergeResolvableAttribute]
        public required CaseStatusEnum Status { get; set; }





        public Guid? MergedIntoCaseId { get; set; }
        public DateTime? MergedAtUtc { get; set; }
        public Guid? MergedByUserId { get; set; }

        public DateTime? DeletionRequestedAtUtc { get; set; }
        public Guid? DeletionRequestedByUserId { get; set; }
        public DateTime? DeletionScheduledForUtc { get; set; }

        public Guid ConcurrencyStamp { get; set; }





        /// <summary>
        /// The Users that are assigned to the Case as a Case Worker.
        /// </summary>
        public ICollection<CaseWorkerEntityModel>? Workers { get; set; }
        /// <summary>
        /// The Users that are assigned to the Case as a Client.
        /// </summary>
        public ICollection<CaseClientEntityModel>? Clients { get; set; }
        /// <summary>
        /// Any Additional Properties created on the Case.
        /// </summary>
        public ICollection<CaseAdditionalPropertyEntityModel>? AdditionalProperties { get; set; }
        /// <summary>
        /// Any Messages created on the Case.
        /// </summary>
        public ICollection<CaseMessageEntityModel>? Messages { get; set; }
        /// <summary>
        /// Any Files created on the Case.
        /// </summary>
        public ICollection<CaseFileEntityModel>? Files { get; set; }
        /// <summary>
        /// Any Timeline Entries created on the Case.
        /// </summary>
        public ICollection<CaseTimelineEntryEntityModel>? TimelineEntries { get; set; }
        /// <summary>
        /// Any Todos created on the Case.
        /// </summary>
        public ICollection<CaseTodoEntityModel>? Todos { get; set; }
        /// <summary>
        /// A Log of Modification Events related to the Case.
        /// </summary>
        public ICollection<LogCaseModificationEventEntityModel>? EventLog { get; set; }
        public CaseEntityModel? MergedIntoCase { get; set; }
        public UserEntityModel? MergedByUser { get; set; }
        public UserEntityModel? DeletionRequestedByUser { get; set; }
        public ICollection<LogCaseMergeEventEntityModel>? MergeEventsAsSurvivor { get; set; }
        public ICollection<LogCaseMergeEventEntityModel>? MergeEventsAsMerged { get; set; }
    }
}
