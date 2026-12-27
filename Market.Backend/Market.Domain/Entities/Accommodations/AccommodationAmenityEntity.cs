using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public sealed class AccommodationAmenityEntity : BaseEntity
{
    public const int NoteMaxLength = 300;

    public int AccommodationId { get; set; }
    public int AmenityId { get; set; }
    public AmenityEntity Amenity { get; set; } = null!;
    public int? Quantity { get; set; }
    public string? GuestNote { get; set; }
}
