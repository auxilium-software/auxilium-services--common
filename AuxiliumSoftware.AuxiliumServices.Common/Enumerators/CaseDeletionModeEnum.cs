using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.Enumerators
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CaseDeletionModeEnum
    {
        [JsonPropertyName("Scheduled")]
        Scheduled,

        [JsonPropertyName("Immediate")]
        Immediate,
    }
}
