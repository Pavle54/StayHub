using Market.Domain.Entities.Accommodations;
using System.Linq.Expressions;

namespace Market.Application.Modules.Accommodations.Queries;

public sealed record OwnerAccommodationDto(
    int Id,
    string Name,
    int CityId,
    int AccommodationTypeId,
    string AccommodationTypeName,
    string? RoomNumber,
    int Capacity,
    decimal BaseNightlyPrice,
    [property: JsonConverter(typeof(JsonStringEnumConverter<AccommodationPublicationStatus>))]
    AccommodationPublicationStatus PublicationStatus)
{
    internal static readonly Expression<Func<AccommodationEntity, OwnerAccommodationDto>> Projection =
        accommodation => new OwnerAccommodationDto(
            accommodation.Id,
            accommodation.Name,
            accommodation.Address.CityId,
            accommodation.AccommodationTypeId,
            accommodation.AccommodationType.Name,
            accommodation.RoomNumber,
            accommodation.Capacity,
            accommodation.BaseNightlyPrice,
            accommodation.PublicationStatus);
}
