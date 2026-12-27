using Market.Application.Common;
using Market.Application.Modules.Accommodations.Queries;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Locations;
using Market.Domain.Entities.Reservations;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationEditIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Route = "/api/owner/accommodations";
    private const string FirstOwner = "vlasnik1@stayhub.test";
    private const string SecondOwner = "vlasnik2@stayhub.test";
    private const string DemoPassword = "StayHubDemo123!";
    private const int SarajevoId = 1;
    private const int MostarId = 2;

    private static async Task<Uri> CreateDraft(HttpClient client, string name, int cityId = SarajevoId, int typeId = 1)
    {
        using var created = await client.PostAsJsonAsync(Route, new
        {
            Name = name, CityId = cityId, AccommodationTypeId = typeId, Capacity = 2, BaseNightlyPrice = 70m
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        return created.Headers.Location!;
    }

    private static object Details(int[] content, bool includeRule = true, int city = MostarId, string street = "Glavna",
        int quantity = 2, bool repeatRule = false, int capacity = 4)
        => new
        {
            Name = "Uređena vikendica", CityId = city, AccommodationTypeId = 2,
            Capacity = capacity, BaseNightlyPrice = 125.50m, Description = "  Pogled na rijeku  ",
            Street = street, StreetNumber = "12A", PostalCode = "88000", ArrivalInstructions = "Plava vrata",
            Amenities = content.Select(id => new { AmenityId = id, Quantity = quantity, GuestNote = "  Za goste  " }),
            HouseRules = includeRule
                ? Enumerable.Repeat(new { RuleKind = "Pets", Decision = "OnRequest", GuestNote = "Uz najavu" }, repeatRule ? 2 : 1).ToArray()
                : []
        };

    [Theory]
    [InlineData(ReservationStatus.Confirmed, 5, true)]
    [InlineData(ReservationStatus.Confirmed, 1, true)]
    [InlineData(ReservationStatus.AwaitingPayment, 3, true)]
    [InlineData(ReservationStatus.Confirmed, 0, false)]
    [InlineData(ReservationStatus.Cancelled, 5, false)]
    public async Task Only_current_and_future_reserved_stays_protect_city_and_capacity(
        ReservationStatus status, int daysUntilDeparture, bool protectedStay)
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var uri = await CreateDraft(owner, $"Rezervacija {Guid.NewGuid():N}");
        var draft = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var listing = await db.Accommodations.SingleAsync(a => a.Id == draft!.Id);
        listing.PublicationStatus = AccommodationPublicationStatus.Published;
        listing.Capacity = 6;
        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
        var departure = DateOnly.FromDateTime(clock.GetLocalNow().DateTime).AddDays(daysUntilDeparture);
        var guestId = await db.Users.Where(u => u.Email == "gost1@stayhub.test").Select(u => u.Id).SingleAsync();
        db.Reservations.Add(new ReservationEntity
        {
            AccommodationId = listing.Id, GuestId = guestId, Status = status, GuestCount = 4,
            CheckInDate = departure.AddDays(-2), CheckOutDate = departure
        });
        await db.SaveChangesAsync();

        var expected = protectedStay ? HttpStatusCode.BadRequest : HttpStatusCode.NoContent;
        using var move = await owner.PutAsJsonAsync(uri, Details([], city: MostarId, capacity: 6));
        Assert.Equal(expected, move.StatusCode);
        var afterMove = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(protectedStay ? SarajevoId : MostarId, afterMove!.CityId);

        using var reduce = await owner.PutAsJsonAsync(uri, Details([], city: afterMove.CityId, capacity: 2));
        Assert.Equal(expected, reduce.StatusCode);
        var saved = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(afterMove.CityId, saved!.CityId);
        Assert.Equal(protectedStay ? 6 : 2, saved.Capacity);

        using var exact = await owner.PutAsJsonAsync(uri, Details([], city: afterMove.CityId, capacity: 4));
        Assert.Equal(HttpStatusCode.NoContent, exact.StatusCode);
    }

    [Fact]
    public async Task Owner_updates_private_address_amenities_and_rules_and_can_remove_and_reselect_them()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var uri = await CreateDraft(owner, "Novi nacrt");
        using var update = await owner.PutAsJsonAsync(uri, Details([1, 5]));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var saved = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal("Pogled na rijeku", saved!.Description);
        Assert.Equal(MostarId, saved.CityId);
        Assert.Equal(2, saved.AccommodationTypeId);
        Assert.Equal(4, saved.Capacity);
        Assert.Equal(125.50m, saved.BaseNightlyPrice);
        Assert.Equal("Glavna", saved.Street);
        Assert.Equal("12A", saved.StreetNumber);
        Assert.Equal("88000", saved.PostalCode);
        Assert.Equal("Plava vrata", saved.ArrivalInstructions);
        Assert.Equal("Draft", saved.PublicationStatus.ToString());
        Assert.Equal(2, saved.Amenities.Count);
        Assert.Contains(saved.Amenities, a => a.AmenityId == 5 && a.Quantity == 2 && a.GuestNote == "Za goste");
        var rule = Assert.Single(saved.HouseRules);
        Assert.Equal("Pets", rule.RuleKind.ToString());
        Assert.Equal("OnRequest", rule.Decision.ToString());
        Assert.Equal("Uz najavu", rule.GuestNote);

        using var remove = await owner.PutAsJsonAsync(uri, Details([1], false));
        remove.EnsureSuccessStatusCode();
        var reduced = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(1, Assert.Single(reduced!.Amenities).AmenityId);
        Assert.Empty(reduced.HouseRules);

        using var reselect = await owner.PutAsJsonAsync(uri, Details([5]));
        reselect.EnsureSuccessStatusCode();
        var restored = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(5, Assert.Single(restored!.Amenities).AmenityId);
        Assert.Single(restored.HouseRules);
    }

    [Fact]
    public async Task Only_the_owner_can_read_or_replace_private_details()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        using var other = await factory.GetAuthenticatedClientAsync(SecondOwner, DemoPassword);
        using var anonymous = factory.CreateClient();
        var uri = await CreateDraft(owner, "Privatni nacrt");
        using var edit = await owner.PutAsJsonAsync(uri, Details([5]));
        edit.EnsureSuccessStatusCode();

        using var get = await other.GetAsync(uri);
        using var put = await other.PutAsJsonAsync(uri, Details([]));
        using var denied = await anonymous.PutAsJsonAsync(uri, Details([]));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
        var saved = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Single(saved!.Amenities);
        var list = await owner.GetStringAsync($"{Route}?search=Ure%C4%91ena");
        Assert.DoesNotContain("streetNumber", list);
        Assert.DoesNotContain("arrivalInstructions", list);
    }

    [Fact]
    public async Task Unavailable_city_unknown_amenity_duplicate_amenity_and_blank_street_leave_the_draft_unchanged()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var uri = await CreateDraft(owner, "Izvorni naziv");
        var invalid = new[]
        {
            Details([1, 1]), Details([999999]), Details([1], city: 999999), Details([], street: "  "),
            Details([1], quantity: 0), Details([2], repeatRule: true)
        };
        foreach (var body in invalid)
        {
            using var result = await owner.PutAsJsonAsync(uri, body);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        }
        var saved = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal("Izvorni naziv", saved!.Name);
        Assert.Equal(SarajevoId, saved.CityId);
        Assert.Null(saved.Street);
        Assert.Empty(saved.Amenities);
    }

    [Fact]
    public async Task Editing_a_hotel_room_excludes_itself_but_rejects_a_duplicate_in_the_destination_city()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var name = $"Hotel {Guid.NewGuid():N}";
        async Task<Uri> CreateRoom(int city)
        {
            using var created = await owner.PostAsJsonAsync(Route, new
            {
                Name = name, CityId = city, AccommodationTypeId = 3, RoomNumber = "501",
                Capacity = 2, BaseNightlyPrice = 90m
            });
            created.EnsureSuccessStatusCode();
            return created.Headers.Location!;
        }
        var uri = await CreateRoom(SarajevoId);
        await CreateRoom(MostarId);
        var data = new
        {
            Name = name, CityId = SarajevoId, AccommodationTypeId = 3, RoomNumber = "501",
            Capacity = 3, BaseNightlyPrice = 120m, Description = "Velika soba",
            Street = "Prva", StreetNumber = "1", Amenities = Array.Empty<object>(), HouseRules = Array.Empty<object>()
        };
        using var saved = await owner.PutAsJsonAsync(uri, data);
        Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
        using var duplicate = await owner.PutAsJsonAsync(uri, data with { CityId = MostarId });
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
        var room = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(1, room!.CityId);
        Assert.Equal(3, room.Capacity);
    }
}
