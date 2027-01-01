using Market.Application.Common;
using Market.Application.Modules.Accommodations.Queries;
using Market.Application.Modules.Accommodations.Queries.Search;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Reservations;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationPublicationIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Route = "/api/owner/accommodations";
    private const string Password = "StayHubDemo123!";

    private static async Task<int> Draft(HttpClient owner)
    {
        using var response = await owner.PostAsJsonAsync(Route, new
        {
            Name = $"Una {Guid.NewGuid():N}", CityId = 1, AccommodationTypeId = 1,
            Capacity = 2, BaseNightlyPrice = 70m
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(response.Headers.Location!))!.Id;
    }

    private static object Details(string name) => new
    {
        Name = name, CityId = 1, AccommodationTypeId = 1, Capacity = 2, BaseNightlyPrice = 70m,
        Description = "Apartman za dvoje", Street = "Privatna ulica", StreetNumber = "12A",
        Amenities = Array.Empty<object>(), HouseRules = Array.Empty<object>()
    };

    [Fact]
    public async Task Only_published_listings_appear_in_search_and_archived_listings_are_locked()
    {
        using var owner = await factory.GetAuthenticatedClientAsync("vlasnik1@stayhub.test", Password);
        using var guest = factory.CreateClient();
        var id = await Draft(owner);
        var uri = $"{Route}/{id}";
        var day = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(45);
        var search = $"/api/accommodations/search?cityId=1&guestCount=2&checkInDate={day:yyyy-MM-dd}&checkOutDate={day.AddDays(1):yyyy-MM-dd}&paging.pageSize=1000";
        async Task<bool> Visible()
        {
            var result = await guest.GetFromJsonAsync<PageResult<SearchAccommodationsQueryDto>>(search);
            return result!.Items.Any(x => x.Id == id);
        }

        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync($"{uri}/withdraw", null)).StatusCode);
        var body = Details($"Una {id}");
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsJsonAsync(uri, body)).StatusCode);
        Assert.False(await Visible());
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.True(await Visible());
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await owner.DeleteAsync(uri)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"{uri}/withdraw", null)).StatusCode);
        Assert.False(await Visible());
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.True(await Visible());
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"{uri}/withdraw", null)).StatusCode);
        using var archived = await owner.DeleteAsync(uri);
        Assert.Equal(HttpStatusCode.OK, archived.StatusCode);
        var saved = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(AccommodationPublicationStatus.Archived, saved!.PublicationStatus);
        Assert.False(await Visible());
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PutAsJsonAsync(uri, body)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await owner.DeleteAsync(uri)).StatusCode);
    }

    [Fact]
    public async Task Only_the_listing_owner_can_remove_a_draft_and_it_disappears_from_the_list()
    {
        using var owner = await factory.GetAuthenticatedClientAsync("vlasnik1@stayhub.test", Password);
        using var other = await factory.GetAuthenticatedClientAsync("vlasnik2@stayhub.test", Password);
        using var anonymous = factory.CreateClient();
        var id = await Draft(owner);
        var uri = $"{Route}/{id}";
        var draft = await owner.GetFromJsonAsync<OwnerAccommodationDetailsDto>(uri);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.DeleteAsync(uri)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsync($"{uri}/withdraw", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync(uri)).StatusCode);

        using var deleted = await owner.DeleteAsync(uri);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.False((await deleted.Content.ReadFromJsonAsync<Dictionary<string, bool>>())!["archived"]);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(uri)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.DeleteAsync(uri)).StatusCode);
        var list = await owner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>($"{Route}?search={Uri.EscapeDataString(draft!.Name)}");
        Assert.Empty(list!.Items);
    }

    [Fact]
    public async Task A_signed_in_non_owner_cannot_manage_publication()
    {
        using var client = await factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);
        var uri = $"{Route}/1";
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync($"{uri}/publish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync($"{uri}/withdraw", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync(uri)).StatusCode);
    }

    [Theory]
    [InlineData(AccommodationPublicationStatus.Withdrawn, ReservationStatus.Confirmed, 14, true)]
    [InlineData(AccommodationPublicationStatus.Withdrawn, ReservationStatus.Confirmed, -1, true)]
    [InlineData(AccommodationPublicationStatus.Draft, ReservationStatus.Confirmed, 14, true)]
    [InlineData(AccommodationPublicationStatus.Withdrawn, ReservationStatus.Confirmed, -2, false)]
    [InlineData(AccommodationPublicationStatus.Withdrawn, ReservationStatus.Confirmed, -4, false)]
    [InlineData(AccommodationPublicationStatus.Withdrawn, ReservationStatus.Cancelled, 14, false)]
    [InlineData(AccommodationPublicationStatus.Draft, ReservationStatus.Cancelled, 14, false)]
    public async Task Removal_protects_confirmed_stays_until_departure_and_preserves_history(
        AccommodationPublicationStatus status, ReservationStatus bookingStatus, int daysToArrival, bool blocked)
    {
        using var owner = await factory.GetAuthenticatedClientAsync("vlasnik1@stayhub.test", Password);
        var id = await Draft(owner);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var listing = await db.Accommodations.SingleAsync(x => x.Id == id);
        listing.PublicationStatus = status;
        var guestId = await db.Users.Where(x => x.Email == "gost1@stayhub.test").Select(x => x.Id).SingleAsync();
        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
        var start = DateOnly.FromDateTime(clock.GetLocalNow().DateTime).AddDays(daysToArrival);
        var reservation = new ReservationEntity
        {
            AccommodationId = id, GuestId = guestId, GuestCount = 2, Status = bookingStatus,
            CheckInDate = start, CheckOutDate = start.AddDays(2)
        };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        using var result = await owner.DeleteAsync($"{Route}/{id}");
        if (blocked)
        {
            Assert.Equal(HttpStatusCode.Conflict, result.StatusCode);
            var error = await result.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            Assert.Contains("potvrđenom rezervacijom", error.GetProperty("message").GetString());
        }
        else
        {
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.True((await result.Content.ReadFromJsonAsync<Dictionary<string, bool>>())!["archived"]);
        }
        db.ChangeTracker.Clear();
        var saved = await db.Accommodations.SingleAsync(x => x.Id == id);
        Assert.Equal(blocked ? status : AccommodationPublicationStatus.Archived, saved.PublicationStatus);
        var preserved = await db.Reservations.SingleAsync(x => x.Id == reservation.Id);
        Assert.Equal(id, preserved.AccommodationId);
        Assert.Equal(bookingStatus, preserved.Status);
    }
}
