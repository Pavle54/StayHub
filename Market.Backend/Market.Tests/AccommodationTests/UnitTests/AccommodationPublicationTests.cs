using Market.Domain.Entities.Accommodations;

namespace Market.Tests.AccommodationTests.UnitTests;

public sealed class AccommodationPublicationTests
{
    private static AccommodationEntity ReadyListing() => new()
    {
        Name = "Apartman Una",
        Description = "Apartman blizu rijeke.",
        AccommodationTypeId = 1,
        Capacity = 2,
        BaseNightlyPrice = 80m,
        Address = new AccommodationAddressEntity { CityId = 1, Street = "Glavna", StreetNumber = "bb" }
    };

    [Fact]
    public void A_city_alone_is_enough_for_a_draft_but_not_for_publication()
    {
        var listing = ReadyListing();
        listing.Address = new AccommodationAddressEntity { CityId = 1 };
        Assert.False(AccommodationPublication.HasRequiredDetails(listing));
        listing.Address.Street = "Glavna";
        listing.Address.StreetNumber = " ";
        Assert.False(AccommodationPublication.HasRequiredDetails(listing));
        listing.Address.StreetNumber = "bb";
        Assert.True(AccommodationPublication.HasRequiredDetails(listing));
    }

    [Fact]
    public void A_hotel_must_identify_the_individual_room()
    {
        var listing = ReadyListing();
        listing.AccommodationTypeId = AccommodationTypeEntity.HotelId;
        Assert.False(AccommodationPublication.HasRequiredDetails(listing));
        listing.RoomNumber = "204";
        Assert.True(AccommodationPublication.HasRequiredDetails(listing));
    }

    [Fact]
    public void A_blank_description_prevents_publication()
    {
        var listing = ReadyListing();
        listing.Description = "  ";
        Assert.False(AccommodationPublication.HasRequiredDetails(listing));
    }

    [Theory]
    [InlineData(AccommodationPublicationStatus.Draft, true)]
    [InlineData(AccommodationPublicationStatus.Withdrawn, true)]
    [InlineData(AccommodationPublicationStatus.Published, false)]
    [InlineData(AccommodationPublicationStatus.Archived, false)]
    public void Only_drafts_and_withdrawn_listings_can_be_published(AccommodationPublicationStatus status, bool allowed)
        => Assert.Equal(allowed, AccommodationPublication.CanPublish(status));

    [Fact]
    public void Only_a_draft_without_reservation_history_can_be_deleted()
    {
        Assert.True(AccommodationPublication.CanDeleteDraft(AccommodationPublicationStatus.Draft, false));
        Assert.False(AccommodationPublication.CanDeleteDraft(AccommodationPublicationStatus.Draft, true));
        Assert.False(AccommodationPublication.CanDeleteDraft(AccommodationPublicationStatus.Withdrawn, false));
    }
}
