using Market.Application.Modules.Accommodations.Queries;
using Market.Domain.Entities.Accommodations;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;

namespace Market.Tests.AccommodationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AccommodationCatalogIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Route = "/api/accommodations/catalog";

    [Fact]
    public async Task Catalog_returns_types_and_categorized_amenities_without_login()
    {
        using var client = factory.CreateClient();
        var catalog = await client.GetFromJsonAsync<AccommodationCatalogDto>(Route);

        Assert.NotNull(catalog);
        Assert.Equal(
            [new AccommodationTypeItem(1, "Apartman", false),
             new AccommodationTypeItem(2, "Vikendica", false),
             new AccommodationTypeItem(3, "Hotel", true)],
            catalog.AccommodationTypes);
        Assert.Equal(18, catalog.Amenities.Count);
        Assert.Equal(6, catalog.Amenities.Select(x => x.CategoryId).Distinct().Count());
        Assert.Contains(catalog.Amenities, x => x.Id == 1 && x.Name == "WiFi" && x.CategoryName == "Internet i zabava");
        Assert.Contains(catalog.Amenities, x => x.Id == 3 && x.Name == "Klima" && x.CategoryName == "Grijanje i hlađenje");
        Assert.Contains(catalog.Amenities, x => x.Id == 5 && x.Name == "Parking" && x.CategoryName == "Parking i pristup");
        Assert.Contains(catalog.Amenities, x => x.Name == "Šporet" && x.CategoryName == "Kuhinjski uređaji");
        Assert.Contains(catalog.Amenities, x => x.Name == "Veš mašina" && x.CategoryName == "Kupatilo i veš");
        Assert.Contains(catalog.Amenities, x => x.Name == "Bazen" && x.CategoryName == "Vanjski prostor i odmor");
    }

    [Fact]
    public async Task Catalog_excludes_deleted_amenities_and_amenities_in_deleted_categories()
    {
        using var client = factory.CreateClient();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var category = new AmenityCategoryEntity { Name = "Test kategorija" };
        var first = new AmenityEntity { Name = "Test A", Category = category };
        var second = new AmenityEntity { Name = "Test B", Category = category };
        db.Amenities.AddRange(first, second);
        await db.SaveChangesAsync();

        db.Amenities.Remove(first);
        await db.SaveChangesAsync();
        var catalog = await client.GetFromJsonAsync<AccommodationCatalogDto>(Route);
        Assert.DoesNotContain(catalog!.Amenities, x => x.Id == first.Id);
        Assert.Contains(catalog.Amenities, x => x.Id == second.Id);

        db.ChangeTracker.Clear();
        db.AmenityCategories.Remove(category);
        await db.SaveChangesAsync();
        catalog = await client.GetFromJsonAsync<AccommodationCatalogDto>(Route);
        Assert.DoesNotContain(catalog!.Amenities, x => x.CategoryId == category.Id);
    }
}
