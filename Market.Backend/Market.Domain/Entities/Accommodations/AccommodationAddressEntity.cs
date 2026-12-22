using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public sealed class AccommodationAddressEntity : BaseEntity
{
    public int AccommodationId { get; set; }
    public int CityId { get; set; }
}
