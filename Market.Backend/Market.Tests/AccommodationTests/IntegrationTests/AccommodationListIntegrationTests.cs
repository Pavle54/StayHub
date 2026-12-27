using Market.Application.Common;
using Market.Application.Modules.Accommodations.Queries;
using Market.Domain.Entities.Accommodations;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationListIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Route = "/api/owner/accommodations";
    private const string FirstOwner = "vlasnik1@stayhub.test";
    private const string SecondOwner = "vlasnik2@stayhub.test";
    private const string DemoPassword = "StayHubDemo123!";
    private const int SarajevoId = 1;
    private const int MostarId = 2;

    private static async Task CreateDraft(
        HttpClient client, string name, int cityId = SarajevoId, int typeId = 1, string? room = null)
    {
        using var created = await client.PostAsJsonAsync(Route, new
        {
            Name = name, CityId = cityId, AccommodationTypeId = typeId,
            RoomNumber = room, Capacity = 2, BaseNightlyPrice = 70m
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
    }

    [Fact]
    public async Task Filtering_precedes_paging_and_counts_only_the_current_owners_matches()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        using var other = await factory.GetAuthenticatedClientAsync(SecondOwner, DemoPassword);
        var name = $"Una{Guid.NewGuid():N}";
        await CreateDraft(owner, name + " A");
        await CreateDraft(owner, name + " B");
        await CreateDraft(owner, name, MostarId);
        await CreateDraft(owner, name, SarajevoId, 2);
        await CreateDraft(other, name);

        var url = $"{Route}?search={name}&cityId={SarajevoId}&accommodationTypeId=1&status=Draft&paging.pageSize=1";
        var first = await owner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>(url);
        var second = await owner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>(url + "&paging.page=2");
        Assert.Equal(2, first!.TotalItems);
        Assert.Equal(2, second!.TotalPages);
        Assert.NotEqual(Assert.Single(first.Items).Id, Assert.Single(second.Items).Id);
        var published = await owner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>($"{Route}?search={name}&status=Published");
        Assert.Empty(published!.Items);
    }

    [Fact]
    public async Task Search_matches_a_trimmed_room_number_and_excludes_other_rooms()
    {
        using var owner = await factory.GetAuthenticatedClientAsync(FirstOwner, DemoPassword);
        var code = Guid.NewGuid().ToString("N")[..10];
        await CreateDraft(owner, "Hotel Drina", typeId: AccommodationTypeEntity.HotelId, room: code);
        await CreateDraft(owner, "Hotel Drina", typeId: AccommodationTypeEntity.HotelId, room: code + "B");

        var result = await owner.GetFromJsonAsync<PageResult<OwnerAccommodationDto>>(
            $"{Route}?search=%20{code}B%20");
        Assert.Equal(1, result!.TotalItems);
        Assert.Equal(code + "B", Assert.Single(result.Items).RoomNumber);
    }
}
