using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects
{
    public class CaseDeletionRequestDTO
    {
        [JsonPropertyName("caseId")]
        public required Guid CaseId { get; init; }

        [JsonPropertyName("title")]
        public required string Title { get; init; }

        [JsonPropertyName("customReference")]
        public string? CustomReference { get; init; }

        [JsonPropertyName("requestedAtUtc")]
        public required DateTime RequestedAtUtc { get; init; }

        [JsonPropertyName("requestedByUserId")]
        public Guid? RequestedByUserId { get; init; }

        [JsonPropertyName("scheduledForUtc")]
        public required DateTime ScheduledForUtc { get; init; }

        [JsonPropertyName("justification")]
        public string? Justification { get; init; }
    }
}
