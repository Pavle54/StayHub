using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Accommodations;

public sealed class AccommodationEntity : BaseEntity
{
    public const int NameMaxLength = 160;
    public const int RoomNumberMaxLength = 20;

    public string Name { get; set; } = string.Empty;
    public const int DescriptionMaxLength = 4000;
    public string? Description { get; set; }
    public string? RoomNumber { get; set; }
    public int OwnerId { get; set; }
    public MarketUserEntity Owner { get; set; } = null!;
    public int AccommodationTypeId { get; set; }
    public AccommodationTypeEntity AccommodationType { get; set; } = null!;
    public int Capacity { get; set; }
    public decimal BaseNightlyPrice { get; set; }
    public AccommodationPublicationStatus PublicationStatus { get; set; } = AccommodationPublicationStatus.Draft;
    public AccommodationAddressEntity Address { get; set; } = null!;
    public List<AccommodationAmenityEntity> Amenities { get; } = [];
    public List<AccommodationHouseRuleEntity> HouseRules { get; } = [];
}
