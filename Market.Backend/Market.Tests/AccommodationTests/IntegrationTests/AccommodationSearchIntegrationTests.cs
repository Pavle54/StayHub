using Market.Application.Common;
using Market.Application.Modules.Accommodations.Queries.Search;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationSearchIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    [Theory]
    [InlineData(0, true)]    // dolazak na dan odlaska: slobodno
    [InlineData(-1, false)]  // preklapa se jedna noć: zauzeto
    public async Task Search_checks_reserved_nights(int daysFromCheckOut, bool expectedAvailable)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var reservation = await db.Reservations.SingleAsync(r => r.Accommodation!.Name == "Apartman Baščaršija");

        var checkIn = reservation.CheckOutDate.AddDays(daysFromCheckOut);
        var checkOut = checkIn.AddDays(3);

        using var client = factory.CreateClient();
        var result = await client.GetFromJsonAsync<PageResult<SearchAccommodationsQueryDto>>(
            $"/api/accommodations/search?cityId=1&guestCount=2&checkInDate={checkIn:yyyy-MM-dd}&checkOutDate={checkOut:yyyy-MM-dd}");

        Assert.Equal(expectedAvailable, result!.Items.Any(x => x.Id == reservation.AccommodationId));
    }
}