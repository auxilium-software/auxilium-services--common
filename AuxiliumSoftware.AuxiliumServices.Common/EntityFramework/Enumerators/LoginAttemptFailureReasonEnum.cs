using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LoginAttemptFailureReasonEnum
    {
        [JsonPropertyName("Auxilium1BCryptMigration")]
        Auxilium1BCryptMigration,

        [JsonPropertyName("AccountLocked")]
        AccountLocked,

        [JsonPropertyName("IpBlocked")]
        IPBlocked,



        // for the following, you can toggle in SystemSettings whether they get logged:

        [JsonPropertyName("InvalidPassword")]
        InvalidPassword,

        [JsonPropertyName("UserNotFound")]
        UserNotFound,
    }
}
