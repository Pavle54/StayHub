namespace Market.Application.Modules.Accommodations.Commands.Update;

public sealed class UpdateAccommodationCommand : AccommodationInput, IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Description { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string StreetNumber { get; init; } = string.Empty;
    public string? PostalCode { get; init; }
    public string? ArrivalInstructions { get; init; }
    public required List<AccommodationAmenityDto> Amenities { get; init; }
    public required List<AccommodationHouseRuleDto> HouseRules { get; init; }
}
