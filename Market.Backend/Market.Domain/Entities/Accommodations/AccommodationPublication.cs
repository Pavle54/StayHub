using static Market.Domain.Entities.Accommodations.AccommodationPublicationStatus;

namespace Market.Domain.Entities.Accommodations;

public static class AccommodationPublication
{
    public static bool CanPublish(AccommodationPublicationStatus status) => status is Draft or Withdrawn;

    public static bool CanDeleteDraft(AccommodationPublicationStatus status, bool hasReservations)
        => status == Draft && !hasReservations;

    public static bool HasRequiredDetails(AccommodationEntity listing)
    {
        return !string.IsNullOrWhiteSpace(listing.Name)
            && !string.IsNullOrWhiteSpace(listing.Description)
            && listing.Capacity > 0 && listing.BaseNightlyPrice > 0
            && listing.AccommodationTypeId > 0
            && (listing.AccommodationTypeId != AccommodationTypeEntity.HotelId ||
                !string.IsNullOrWhiteSpace(listing.RoomNumber))
            && listing.Address is { CityId: > 0 } address
            && !string.IsNullOrWhiteSpace(address.Street)
            && !string.IsNullOrWhiteSpace(address.StreetNumber);
    }
}
