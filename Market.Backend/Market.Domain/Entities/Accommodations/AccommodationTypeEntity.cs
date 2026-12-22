using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public sealed class AccommodationTypeEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
