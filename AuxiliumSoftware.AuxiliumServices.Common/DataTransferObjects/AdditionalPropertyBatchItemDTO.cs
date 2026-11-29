namespace AuxiliumSoftware.AuxiliumServices.Common.DataTransferObjects
{
    public class AdditionalPropertyBatchItemDTO
    {
        public required string DisplayName { get; init; }

        public string? CanonicalName { get; init; }

        public required string Content { get; init; }

        public string ContentType { get; init; } = "text/plain";

        public Guid? GroupId { get; init; }
    }
}
