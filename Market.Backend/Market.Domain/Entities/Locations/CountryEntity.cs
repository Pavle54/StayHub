using Market.Domain.Common;
namespace Market.Domain.Entities.Locations
{
    public class CountryEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public IReadOnlyCollection<CityEntity> Cities { get;private set; } = new List<CityEntity>();


        public static class Constraints
        {
            public const int NameMaxLength = 100;
            public const int CodeLength = 2;

        }
    }
}