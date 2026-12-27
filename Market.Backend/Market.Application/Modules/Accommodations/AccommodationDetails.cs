using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations;

public sealed record AccommodationAmenityDto(int AmenityId, int? Quantity, string? GuestNote);

public sealed record AccommodationHouseRuleDto(
    [property: JsonConverter(typeof(JsonStringEnumConverter<HouseRuleKind>))]
    HouseRuleKind RuleKind,
    [property: JsonConverter(typeof(JsonStringEnumConverter<HouseRuleDecision>))]
    HouseRuleDecision Decision,
    string? GuestNote);
