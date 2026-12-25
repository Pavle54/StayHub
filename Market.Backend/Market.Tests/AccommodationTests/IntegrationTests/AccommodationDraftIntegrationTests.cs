using Market.Application.Common;
using Market.Application.Modules.Accommodations.Queries;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Locations;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationDraftIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Route = "/api/owner/accommodations";
    private const string FirstOwner = "vlasnik1@stayhub.test";
    private const string SecondOwner = "vlasnik2@stayhub.test";
    private const string DemoPassword = "StayHubDemo123!";
    private const int SarajevoId = 1;
    private const int MostarId = 2;

    [Fact]
    public async Task Create_saves_a_draft_and_its_address_for_the_signed_in_owner()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var lookups = await owner.GetFromJsonAsync<AccommodationLookupsDto>($"{Route}/lookups");
        var city = Assert.Single(lookups!.Cities, city => city.Id == SarajevoId);
        Assert.Equal("Sarajevo", city.Name);
        var type = Assert.Single(lookups.AccommodationTypes, x => x.Name == "Apartman");

        using var created = await owner.PostAsJsonAsync(Route, new
        {
            Name = "  Probni nacrt  ",
            CityId = city.Id,
            AccommodationTypeId = type.Id,
            Capacity = 3,
            BaseNightlyPrice = 89.50m
        });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);

        var saved = await owner.GetFromJsonAsync<OwnerAccommodationDto>(created.Headers.Location);
        Assert.NotNull(saved);
        Assert.Equal("Probni nacrt", saved.Name);
        Assert.Equal(AccommodationPublicationStatus.Draft, saved.PublicationStatus);
        Assert.Equal(city.Id, saved.CityId);
        Assert.Equal(type.Id, saved.AccommodationTypeId);
        Assert.Equal(89.50m, saved.BaseNightlyPrice);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var address = await db.Set<AccommodationAddressEntity>().SingleAsync(x => x.AccommodationId == saved.Id);
        Assert.Equal(city.Id, address.CityId);
        var ownerId = await db.Users.Where(user => user.Email == FirstOwner).Select(user => user.Id).SingleAsync();
        var persistedOwnerId = await db.Accommodations.Where(x => x.Id == saved.Id).Select(x => x.OwnerId).SingleAsync();
        Assert.Equal(ownerId, persistedOwnerId);
    }

    [Fact]
    public async Task Owner_list_and_details_exclude_other_owners_drafts()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        using var otherOwner = await factory.GetAuthenticatedClientAsync(SecondOwner, DemoPassword);
        var name = $"Nacrt {Guid.NewGuid():N}";
        using var created = await owner.PostAsJsonAsync(Route,
            new { Name = name, CityId = SarajevoId, AccommodationTypeId = 1, Capacity = 2, BaseNightlyPrice = 50m });
        created.EnsureSuccessStatusCode();

        var ownList = await owner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>(Route);
        var otherList = await otherOwner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>(Route);
        using var otherGet = await otherOwner.GetAsync(created.Headers.Location);

        Assert.Contains(ownList!.Items, item => item.Name == name);
        Assert.DoesNotContain(otherList!.Items, item => item.Name == name);
        Assert.Equal(HttpStatusCode.NotFound, otherGet.StatusCode);
    }

    [Fact]
    public async Task Owner_api_requires_sign_in_and_the_owner_role()
    {
        using var anonymous = factory.CreateClient();
        using var nonOwner = await factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        using var anonymousResult = await anonymous.GetAsync(Route);
        using var nonOwnerResult = await nonOwner.GetAsync($"{Route}/lookups");
        using var nonOwnerCreate = await nonOwner.PostAsJsonAsync(Route,
            new { Name = "Smještaj", CityId = 1, AccommodationTypeId = 1, Capacity = 2, BaseNightlyPrice = 75m });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResult.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, nonOwnerResult.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, nonOwnerCreate.StatusCode);
    }

    [Fact]
    public async Task Deleted_cities_are_excluded_from_lookups_and_rejected_for_drafts()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var deletedCity = new CityEntity { Name = $"Grad {Guid.NewGuid():N}", CountryId = 1 };
        db.Cities.Add(deletedCity);
        await db.SaveChangesAsync();
        db.Cities.Remove(deletedCity);
        await db.SaveChangesAsync();

        var lookups = await owner.GetFromJsonAsync<AccommodationLookupsDto>($"{Route}/lookups");
        Assert.DoesNotContain(lookups!.Cities, city => city.Id == deletedCity.Id);

        var name = $"Nacrt s obrisanim gradom {Guid.NewGuid():N}";
        using var response = await owner.PostAsJsonAsync(Route,
            new { Name = name, CityId = deletedCity.Id, AccommodationTypeId = 1, Capacity = 2, BaseNightlyPrice = 50m });
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(error!.Errors!, entry => entry.Field == "cityId");
        Assert.False(await db.Accommodations.AnyAsync(x => x.Name == name));
    }

    [Fact]
    public async Task Same_owner_can_list_room_204_in_same_named_hotels_in_different_cities()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        Task<HttpResponseMessage> CreateRoom(int cityId) => owner.PostAsJsonAsync(Route, new
        {
            Name = "Hotel Una", CityId = cityId, AccommodationTypeId = AccommodationTypeEntity.HotelId,
            RoomNumber = "204", Capacity = 2, BaseNightlyPrice = 120m
        });

        using var sarajevo = await CreateRoom(SarajevoId);
        using var mostar = await CreateRoom(MostarId);
        Assert.Equal(HttpStatusCode.Created, sarajevo.StatusCode);
        Assert.Equal(HttpStatusCode.Created, mostar.StatusCode);
        var first = await owner.GetFromJsonAsync<OwnerAccommodationDto>(sarajevo.Headers.Location);
        var second = await owner.GetFromJsonAsync<OwnerAccommodationDto>(mostar.Headers.Location);
        Assert.Equal(SarajevoId, first!.CityId);
        Assert.Equal(MostarId, second!.CityId);
        Assert.NotEqual(first.Id, second.Id);

        using var duplicate = await CreateRoom(MostarId);
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
        var error = await duplicate.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, entry => entry.Field == "roomNumber");
    }

    [Fact]
    public async Task Hotel_rooms_have_separate_listing_ids_and_reject_duplicates()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var lookups = await owner.GetFromJsonAsync<AccommodationLookupsDto>($"{Route}/lookups");
        Assert.Equal(new[] { "Apartman", "Vikendica", "Hotel" }, lookups!.AccommodationTypes.Select(x => x.Name));
        var hotel = Assert.Single(lookups.AccommodationTypes, x => x.RequiresRoomNumber);
        Assert.Equal(3, hotel.Id);

        Task<HttpResponseMessage> CreateRoom(string number, int capacity) => owner.PostAsJsonAsync(Route, new
        {
            Name = "Hotel Sarajevo", CityId = SarajevoId, AccommodationTypeId = hotel.Id,
            RoomNumber = number, Capacity = capacity, BaseNightlyPrice = 120m
        });

        using var first = await CreateRoom(" 204 ", 2);
        using var second = await CreateRoom("205", 3);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var room204 = await owner.GetFromJsonAsync<OwnerAccommodationDto>(first.Headers.Location);
        var room205 = await owner.GetFromJsonAsync<OwnerAccommodationDto>(second.Headers.Location);
        Assert.Equal("204", room204!.RoomNumber);
        Assert.Equal("205", room205!.RoomNumber);
        Assert.Equal(2, room204.Capacity);
        Assert.Equal(3, room205.Capacity);
        Assert.NotEqual(room204.Id, room205.Id);

        using var duplicate = await CreateRoom("204", 3);
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
    }

    [Theory]
    [InlineData(3, null)]
    [InlineData(3, "   ")]
    [InlineData(3, "123456789012345678901")]
    [InlineData(1, "204")]
    [InlineData(2, "204")]
    public async Task Room_number_is_required_only_for_hotels(int typeId, string? roomNumber)
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        using var result = await owner.PostAsJsonAsync(Route, new
        {
            Name = "Test", CityId = SarajevoId, AccommodationTypeId = typeId,
            RoomNumber = roomNumber, Capacity = 2, BaseNightlyPrice = 90m
        });
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        var error = await result.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, entry => entry.Field == "roomNumber");
    }

    [Theory]
    [InlineData("  ", SarajevoId, 1, 3, 90.00, "name")]
    [InlineData("Nacrt", SarajevoId, 1, 0, 90.00, "capacity")]
    [InlineData("Nacrt", SarajevoId, 1, 3, 1.001, "baseNightlyPrice")]
    [InlineData("Nacrt", 99999, 1, 3, 90.00, "cityId")]
    [InlineData("Nacrt", SarajevoId, 99999, 3, 90.00, "accommodationTypeId")]
    public async Task Invalid_draft_returns_a_field_error(
        string name, int cityId, int accommodationTypeId, int capacity, double price, string field)
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        using var response = await owner.PostAsJsonAsync(Route, new
        {
            Name = name,
            CityId = cityId,
            AccommodationTypeId = accommodationTypeId,
            Capacity = capacity,
            BaseNightlyPrice = (decimal)price
        });
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(error!.Errors!, entry => entry.Field == field);
    }
}
