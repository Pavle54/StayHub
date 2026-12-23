using Market.Domain.Common;
namespace Market.Domain.Entities.Locations
{
    public class CityEntity:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public CountryEntity? Country { get; set; }

        public static class Constraints
        {
            public const int NameMaxLength = 100;
        }
    }
}
