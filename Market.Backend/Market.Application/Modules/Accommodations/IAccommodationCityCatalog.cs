namespace Market.Application.Modules.Accommodations;

public sealed record AccommodationLookupItem(int Id, string Name);

/// <summary>Shared city catalog for owner drafts.</summary>
public interface IAccommodationCityCatalog
{
    Task<IReadOnlyList<AccommodationLookupItem>> ListCitiesAsync(CancellationToken ct);
    Task<bool> ContainsCityAsync(int cityId, CancellationToken ct);
}
