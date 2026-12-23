namespace Market.Application.Modules.Locations.Countries.Queries.List
{
    public sealed class ListCountriesQueryDto
    {
        public required int Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
    }
}
