using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public sealed class AccommodationAddressEntity : BaseEntity
{
    public static class Constraints
    {
        public const int StreetMaxLength = 160;
        public const int StreetNumberMaxLength = 20;
        public const int PostalCodeMaxLength = 16;
        public const int InstructionsMaxLength = 1000;
    }

    public int AccommodationId { get; set; }
    public int CityId { get; set; }
    public string? Street { get; set; }
    public string? StreetNumber { get; set; }
    public string? PostalCode { get; set; }
    public string? ArrivalInstructions { get; set; }
}
