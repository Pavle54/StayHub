using Market.Application.Common;
using Market.Application.Modules.Accommodations;
using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Accommodations.Queries;
using Market.Domain.Entities.Accommodations;
using Market.Shared.Dtos;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationDraftIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Route = "/api/owner/accommodations";
    private const string FirstOwner = "vlasnik1@stayhub.test";
    private const string SecondOwner = "vlasnik2@stayhub.test";
    private const string DemoPassword = "StayHubDemo123!";
    private const int TestCityId = 101;

    [Fact]
    public async Task Create_saves_a_draft_and_its_address_for_the_signed_in_owner()
    {
        using var app = WithTestCityCatalog();
        using var owner = await SignInOwnerAsync(app);
        var lookups = await owner.GetFromJsonAsync<AccommodationLookupsDto>($"{Route}/lookups");
        var city = Assert.Single(lookups!.Cities);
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

        await using var scope = app.Services.CreateAsyncScope();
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
        using var app = WithTestCityCatalog();
        using var owner = await SignInOwnerAsync(app);
        using var otherOwner = await SignInOwnerAsync(app, SecondOwner);
        var name = $"Nacrt {Guid.NewGuid():N}";
        using var created = await owner.PostAsJsonAsync(Route,
            new { Name = name, CityId = TestCityId, AccommodationTypeId = 1, Capacity = 2, BaseNightlyPrice = 50m });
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
    public async Task Draft_requires_a_city_from_the_catalog()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var lookups = await owner.GetFromJsonAsync<AccommodationLookupsDto>($"{Route}/lookups");
        Assert.Empty(lookups!.Cities);
        Assert.NotEmpty(lookups.AccommodationTypes);

        var name = $"Nacrt bez kataloga {Guid.NewGuid():N}";
        using var response = await owner.PostAsJsonAsync(Route,
            new { Name = name, CityId = TestCityId, AccommodationTypeId = 1, Capacity = 2, BaseNightlyPrice = 50m });
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(error!.Errors!, entry => entry.Field == "cityId");
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        Assert.False(await db.Accommodations.AnyAsync(x => x.Name == name));
    }

    [Theory]
    [InlineData("  ", TestCityId, 1, 3, 90.00, "name")]
    [InlineData("Nacrt", TestCityId, 1, 0, 90.00, "capacity")]
    [InlineData("Nacrt", TestCityId, 1, 3, 1.001, "baseNightlyPrice")]
    [InlineData("Nacrt", 99999, 1, 3, 90.00, "cityId")]
    [InlineData("Nacrt", TestCityId, 99999, 3, 90.00, "accommodationTypeId")]
    public async Task Invalid_draft_returns_a_field_error(
        string name, int cityId, int accommodationTypeId, int capacity, double price, string field)
    {
        using var app = WithTestCityCatalog();
        using var owner = await SignInOwnerAsync(app);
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

    private WebApplicationFactory<Program> WithTestCityCatalog()
        => factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<IAccommodationCityCatalog>(new TestCityCatalog())));

    private static async Task<HttpClient> SignInOwnerAsync(WebApplicationFactory<Program> app, string email = FirstOwner)
    {
        var client = app.CreateClient();
        using var response = await client.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = DemoPassword });
        response.EnsureSuccessStatusCode();
        var session = await response.Content.ReadFromJsonAsync<LoginCommandDto>()
            ?? throw new InvalidOperationException("Login response is empty.");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return client;
    }

    private sealed class TestCityCatalog : IAccommodationCityCatalog
    {
        public Task<IReadOnlyList<AccommodationLookupItem>> ListCitiesAsync(CancellationToken ct)
            => Task.FromResult<IReadOnlyList<AccommodationLookupItem>>([new(TestCityId, "Testni grad")]);

        public Task<bool> ContainsCityAsync(int cityId, CancellationToken ct)
            => Task.FromResult(cityId == TestCityId);
    }
}
