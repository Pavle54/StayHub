using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public sealed class AccommodationTypeEntity : BaseEntity
{
    public const int HotelId = 3;

    public static class Constraints
    {
        public const int NameMaxLength = 80;
    }

    public string Name { get; set; } = string.Empty;
}
