using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects
{
    public class CaseDeletionResultDTO
    {
        [JsonPropertyName("deletionEventId")]
        public required Guid DeletionEventId { get; init; }

        [JsonPropertyName("caseId")]
        public required Guid CaseId { get; init; }

        [JsonPropertyName("mergedCasesDeleted")]
        public required int MergedCasesDeleted { get; init; }

        [JsonPropertyName("filesDeleted")]
        public required int FilesDeleted { get; init; }

        [JsonPropertyName("messagesDeleted")]
        public required int MessagesDeleted { get; init; }

        [JsonPropertyName("todosDeleted")]
        public required int TodosDeleted { get; init; }

        [JsonPropertyName("timelineEntriesDeleted")]
        public required int TimelineEntriesDeleted { get; init; }

        [JsonPropertyName("additionalPropertiesDeleted")]
        public required int AdditionalPropertiesDeleted { get; init; }

        [JsonPropertyName("clientsUnassigned")]
        public required int ClientsUnassigned { get; init; }

        [JsonPropertyName("workersUnassigned")]
        public required int WorkersUnassigned { get; init; }

        [JsonPropertyName("calendarEventsUnlinked")]
        public required int CalendarEventsUnlinked { get; init; }

        [JsonPropertyName("fileContentsNotRemoved")]
        public required int FileContentsNotRemoved { get; init; }
    }
}
