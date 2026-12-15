using AuxiliumSoftware.AuxiliumServices.Common.Enumerators;

namespace AuxiliumSoftware.AuxiliumServices.Common.Exceptions
{
    public class CaseDeletionRejectedException : Exception
    {
        public CaseDeletionRejectionReasonEnum Reason { get; }

        public CaseDeletionRejectedException(CaseDeletionRejectionReasonEnum reason, string message)
            : base(message)
        {
            Reason = reason;
        }
    }
}
