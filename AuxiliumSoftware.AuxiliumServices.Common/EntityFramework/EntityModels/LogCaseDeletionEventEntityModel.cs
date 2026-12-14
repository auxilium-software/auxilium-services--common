using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Abstractions;

namespace AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels
{
    public class LogCaseDeletionEventEntityModel : EntityModelBase
    {
        public required Guid CreatedByUserId { get; set; }

        public required Guid DeletedCaseId { get; set; }





        public required string Justification { get; set; }





        public required int MergedCasesDeleted { get; set; }
        public required int FilesDeleted { get; set; }
        public required int MessagesDeleted { get; set; }
        public required int TodosDeleted { get; set; }
        public required int TimelineEntriesDeleted { get; set; }
        public required int AdditionalPropertiesDeleted { get; set; }
        public required int ClientsUnassigned { get; set; }
        public required int WorkersUnassigned { get; set; }
        public required int CalendarEventsUnlinked { get; set; }





        public UserEntityModel? CreatedByUser { get; set; }
    }
}
