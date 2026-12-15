using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CaseDeletionEventTypeEnum
    {
        [JsonPropertyName("Requested")]
        Requested,

        [JsonPropertyName("Cancelled")]
        Cancelled,

        [JsonPropertyName("Completed")]
        Completed,
    }
}
