using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects
{
    /// <summary>
    /// Represents the response from a reCAPTCHA verification request.
    /// </summary>
    internal class RecaptchaResponseDTO
    {
        /// <summary>
        /// Whether the reCAPTCHA verification was successful.
        /// </summary>
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        /// <summary>
        /// The timestamp of the challenge.
        /// </summary>
        [JsonPropertyName("challengeTs")]
        public DateTime ChallengeTs { get; set; }

        /// <summary>
        /// The hostname of the site where the reCAPTCHA was solved.
        /// </summary>
        [JsonPropertyName("hostname")]
        public string? Hostname { get; set; }

        /// <summary>
        /// The score assigned by reCAPTCHA (v3 only).
        /// </summary>
        [JsonPropertyName("score")]
        public double? Score { get; set; }

        /// <summary>
        /// The action name for reCAPTCHA (v3 only).
        /// </summary>
        [JsonPropertyName("action")]
        public string? Action { get; set; }

        /// <summary>
        /// Any error codes returned by the reCAPTCHA service.
        /// </summary>
        [JsonPropertyName("errorCodes")]
        public string[]? ErrorCodes { get; set; }
    }
}
