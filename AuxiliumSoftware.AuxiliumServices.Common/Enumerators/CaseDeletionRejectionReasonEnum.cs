using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.Enumerators
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CaseDeletionRejectionReasonEnum
    {
        [JsonPropertyName("NotFound")]
        NotFound,

        [JsonPropertyName("Invalid")]
        Invalid,

        [JsonPropertyName("Conflict")]
        Conflict,
    }
}
