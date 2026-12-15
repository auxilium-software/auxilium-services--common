using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Abstractions;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators;

namespace AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels
{
    public class LogCaseDeletionEventEntityModel : EntityModelBase
    {
        public Guid? CreatedByUserId { get; set; }

        public required Guid CaseId { get; set; }

        public required CaseDeletionEventTypeEnum EventType { get; set; }





        public string? Justification { get; set; }

        public DateTime? ScheduledForUtc { get; set; }





        public int? MergedCasesDeleted { get; set; }
        public int? FilesDeleted { get; set; }
        public int? MessagesDeleted { get; set; }
        public int? TodosDeleted { get; set; }
        public int? TimelineEntriesDeleted { get; set; }
        public int? AdditionalPropertiesDeleted { get; set; }
        public int? ClientsUnassigned { get; set; }
        public int? WorkersUnassigned { get; set; }
        public int? CalendarEventsDeleted { get; set; }





        public UserEntityModel? CreatedByUser { get; set; }
    }
}
