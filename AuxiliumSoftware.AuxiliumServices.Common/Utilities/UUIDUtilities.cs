using AuxiliumSoftware.AuxiliumServices.Common.Enumerators;
using System.Security.Cryptography;
using System.Text;

namespace AuxiliumSoftware.AuxiliumServices.Common.Utilities
{
    public static class UUIDUtilities
    {
        private static readonly Guid RootNamespace = new("fae310ca-c10b-4234-b161-4b96639a2fae");  // randomly generated - do NOT change this value once it is set, as it will break UUID generation for all existing database objects.

        private static readonly Dictionary<DatabaseObjectTypeEnum, string> NamespacePaths = new()
        {
            [DatabaseObjectTypeEnum.Calendar_Event]                                    = "Auxilium.3.DatabaseObject.MariaDb.Calendar.Event",
            [DatabaseObjectTypeEnum.Calendar_EventInvite]                              = "Auxilium.3.DatabaseObject.MariaDb.Calendar.EventInvite",



            [DatabaseObjectTypeEnum.System_Waf_IpWhitelistEntry]                       = "Auxilium.3.DatabaseObject.MariaDb.System.Waf.IpWhitelistEntry",
            [DatabaseObjectTypeEnum.System_Waf_IpBlacklistEntry]                       = "Auxilium.3.DatabaseObject.MariaDb.System.Waf.IpBlacklistEntry",
            [DatabaseObjectTypeEnum.System_Waf_UserWhitelistEntry]                     = "Auxilium.3.DatabaseObject.MariaDb.System.Waf.UserWhitelistEntry",
            [DatabaseObjectTypeEnum.System_Waf_UserBlacklistEntry]                     = "Auxilium.3.DatabaseObject.MariaDb.System.Waf.UserBlacklistEntry",

            [DatabaseObjectTypeEnum.System_BulletinEntry]                              = "Auxilium.3.DatabaseObject.MariaDb.System.BulletinEntry",
            [DatabaseObjectTypeEnum.System_MetricEntry]                                = "Auxilium.3.DatabaseObject.MariaDb.System.MetricEntry",
            [DatabaseObjectTypeEnum.System_SettingEntry]                               = "Auxilium.3.DatabaseObject.MariaDb.System.SettingEntry",



            [DatabaseObjectTypeEnum.User]                                              = "Auxilium.3.DatabaseObject.MariaDb.User",
            [DatabaseObjectTypeEnum.User_AdditionalProperty]                           = "Auxilium.3.DatabaseObject.MariaDb.User.AdditionalProperty",
            [DatabaseObjectTypeEnum.User_AdditionalProperty_Group]                     = "Auxilium.3.DatabaseObject.MariaDb.User.AdditionalProperty.Group",
            [DatabaseObjectTypeEnum.User_AdditionalProperty_Group_Translation]         = "Auxilium.3.DatabaseObject.MariaDb.User.AdditionalProperty.Group.Translation",
            [DatabaseObjectTypeEnum.User_AdditionalProperty_Definition]                = "Auxilium.3.DatabaseObject.MariaDb.User.AdditionalProperty.Definition",
            [DatabaseObjectTypeEnum.User_AdditionalProperty_Definition_Translation]    = "Auxilium.3.DatabaseObject.MariaDb.User.AdditionalProperty.Definition.Translation",
            [DatabaseObjectTypeEnum.User_AdditionalProperty_Definition_Alias]          = "Auxilium.3.DatabaseObject.MariaDb.User.AdditionalProperty.Definition.Alias",
            [DatabaseObjectTypeEnum.User_File]                                         = "Auxilium.3.DatabaseObject.MariaDb.User.File",
            [DatabaseObjectTypeEnum.User_RefreshToken]                                 = "Auxilium.3.DatabaseObject.MariaDb.User.RefreshToken",
            [DatabaseObjectTypeEnum.User_TotpRecoveryCode]                             = "Auxilium.3.DatabaseObject.MariaDb.User.TotpRecoveryCode",
            [DatabaseObjectTypeEnum.User_WemwbsAssessment]                             = "Auxilium.3.DatabaseObject.MariaDb.User.WemwbsAssessment",
            [DatabaseObjectTypeEnum.User_PasswordSetToken]                             = "Auxilium.3.DatabaseObject.MariaDb.User.PasswordSetToken",



            [DatabaseObjectTypeEnum.Case]                                              = "Auxilium.3.DatabaseObject.MariaDb.Case",
            [DatabaseObjectTypeEnum.Case_AdditionalProperty]                           = "Auxilium.3.DatabaseObject.MariaDb.Case.AdditionalProperty",
            [DatabaseObjectTypeEnum.Case_AdditionalProperty_Group]                     = "Auxilium.3.DatabaseObject.MariaDb.Case.AdditionalProperty.Group",
            [DatabaseObjectTypeEnum.Case_AdditionalProperty_Group_Translation]         = "Auxilium.3.DatabaseObject.MariaDb.Case.AdditionalProperty.Group.Translation",
            [DatabaseObjectTypeEnum.Case_AdditionalProperty_Definition]                = "Auxilium.3.DatabaseObject.MariaDb.Case.AdditionalProperty.Definition",
            [DatabaseObjectTypeEnum.Case_AdditionalProperty_Definition_Translation]    = "Auxilium.3.DatabaseObject.MariaDb.Case.AdditionalProperty.Definition.Translation",
            [DatabaseObjectTypeEnum.Case_AdditionalProperty_Definition_Alias]          = "Auxilium.3.DatabaseObject.MariaDb.Case.AdditionalProperty.Definition.Alias",
            [DatabaseObjectTypeEnum.Case_Worker]                                       = "Auxilium.3.DatabaseObject.MariaDb.Case.Worker",
            [DatabaseObjectTypeEnum.Case_Client]                                       = "Auxilium.3.DatabaseObject.MariaDb.Case.Client",
            [DatabaseObjectTypeEnum.Case_Message]                                      = "Auxilium.3.DatabaseObject.MariaDb.Case.Message",
            [DatabaseObjectTypeEnum.Case_File]                                         = "Auxilium.3.DatabaseObject.MariaDb.Case.File",
            [DatabaseObjectTypeEnum.Case_TimelineEntry]                                = "Auxilium.3.DatabaseObject.MariaDb.Case.TimelineEntry",
            [DatabaseObjectTypeEnum.Case_Todo]                                         = "Auxilium.3.DatabaseObject.MariaDb.Case.Todo",



            [DatabaseObjectTypeEnum.Enumerator]                                        = "Auxilium.3.DatabaseObject.MariaDb.Enumerator",
            [DatabaseObjectTypeEnum.Enumerator_Translation]                            = "Auxilium.3.DatabaseObject.MariaDb.Enumerator.Translation",
            [DatabaseObjectTypeEnum.Enumerator_Value]                                  = "Auxilium.3.DatabaseObject.MariaDb.Enumerator.Value",
            [DatabaseObjectTypeEnum.Enumerator_ValueTranslation]                       = "Auxilium.3.DatabaseObject.MariaDb.Enumerator.ValueTranslation",



            [DatabaseObjectTypeEnum.Log_CaseModification_EventEntry]                   = "Auxilium.3.DatabaseObject.MariaDb.Log.CaseModification.EventEntry",
            [DatabaseObjectTypeEnum.Log_CaseMessageReadBy_EventEntry]                  = "Auxilium.3.DatabaseObject.MariaDb.Log.CaseMessageReadBy.EventEntry",
            [DatabaseObjectTypeEnum.Log_CaseMerge_EventEntry]                          = "Auxilium.3.DatabaseObject.MariaDb.Log.CaseMerge.EventEntry",
            [DatabaseObjectTypeEnum.Log_CaseMerge_RowChange_EventEntry]                = "Auxilium.3.DatabaseObject.MariaDb.Log.CaseMerge.RowChange.EventEntry",
            [DatabaseObjectTypeEnum.Log_CaseDeletion_EventEntry]                       = "Auxilium.3.DatabaseObject.MariaDb.Log.CaseDeletion.EventEntry",
            [DatabaseObjectTypeEnum.Log_UserMerge_EventEntry]                          = "Auxilium.3.DatabaseObject.MariaDb.Log.UserMerge.EventEntry",
            [DatabaseObjectTypeEnum.Log_UserMerge_RowChange_EventEntry]                = "Auxilium.3.DatabaseObject.MariaDb.Log.UserMerge.RowChange.EventEntry",

            [DatabaseObjectTypeEnum.Log_LoginAttempt_EventEntry]                       = "Auxilium.3.DatabaseObject.MariaDb.Log.LoginAttempt.EventEntry",

            [DatabaseObjectTypeEnum.Log_SystemMessageQueue_EmailSent_EventEntry]       = "Auxilium.3.DatabaseObject.MariaDb.Log.System.MessageQueue.EmailSent.EventEntry",
            [DatabaseObjectTypeEnum.Log_SystemMessageQueue_FailedAction_EventEntry]    = "Auxilium.3.DatabaseObject.MariaDb.Log.System.MessageQueue.FailedAction.EventEntry",

            [DatabaseObjectTypeEnum.Log_SystemBulletin_EntryDismissal_EventEntry]      = "Auxilium.3.DatabaseObject.MariaDb.Log.System.BulletinEntry.Dismissal.EventEntry",
            [DatabaseObjectTypeEnum.Log_SystemBulletin_EntryView_EventEntry]           = "Auxilium.3.DatabaseObject.MariaDb.Log.System.BulletinEntry.View.EventEntry",

            [DatabaseObjectTypeEnum.Log_UserModification_EventEntry]                   = "Auxilium.3.DatabaseObject.MariaDb.Log.UserModification.EventEntry",
        };


        private static readonly Dictionary<DatabaseObjectTypeEnum, Guid> NamespaceUuids =
            NamespacePaths.ToDictionary(
                kvp => kvp.Key,
                kvp => GenerateV5(RootNamespace, kvp.Value)
            );

        public static Guid GetNamespace(DatabaseObjectTypeEnum objectType)
        {
            if (!NamespaceUuids.TryGetValue(objectType, out var namespaceId))
            {
                throw new InvalidOperationException(
                    $"No UUID namespace path is registered for {nameof(DatabaseObjectTypeEnum)}.{objectType}. " +
                    $"Add one to {nameof(UUIDUtilities)}.{nameof(NamespacePaths)}."
                );
            }

            return namespaceId;
        }

        public static Guid GenerateV5(DatabaseObjectTypeEnum objectType)
        {
            var namespaceId = GetNamespace(objectType);
            var name = $"{DateTime.UtcNow.Ticks}_{Guid.NewGuid()}";

            return GenerateV5(namespaceId, name);
        }

        public static Guid GenerateV5(Guid namespaceId, string name)
        {
            var namespaceBytes = namespaceId.ToByteArray();
            var nameBytes = Encoding.UTF8.GetBytes(name);

            // Guid.ToByteArray() is little-endian in its first three fields; RFC 4122 hashes network (big-endian) order.
            SwapByteOrder(namespaceBytes);

            var hash = SHA1.HashData(namespaceBytes.Concat(nameBytes).ToArray());

            var newGuid = new byte[16];
            Array.Copy(hash, 0, newGuid, 0, 16);

            newGuid[6] = (byte)(newGuid[6] & 0x0F | 0x50); // Version 5
            newGuid[8] = (byte)(newGuid[8] & 0x3F | 0x80); // RFC 4122 variant

            // Back to the little-endian layout that the Guid(byte[]) constructor expects.
            SwapByteOrder(newGuid);

            return new Guid(newGuid);
        }

        private static void SwapByteOrder(byte[] guid)
        {
            SwapBytes(guid, 0, 3);
            SwapBytes(guid, 1, 2);
            SwapBytes(guid, 4, 5);
            SwapBytes(guid, 6, 7);
        }

        private static void SwapBytes(byte[] guid, int left, int right)
        {
            (guid[left], guid[right]) = (guid[right], guid[left]);
        }
    }
}
