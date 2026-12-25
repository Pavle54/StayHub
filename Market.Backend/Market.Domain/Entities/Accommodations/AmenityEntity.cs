using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public sealed class AmenityEntity : BaseEntity
{
    public static class Constraints
    {
        public const int NameMaxLength = 80;
    }

    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public AmenityCategoryEntity Category { get; set; } = null!;
}
