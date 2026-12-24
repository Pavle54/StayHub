namespace Market.Application.Modules.Accommodations.Commands.CreateDraft;

public sealed class CreateAccommodationDraftCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
    public int CityId { get; init; }
    public int AccommodationTypeId { get; init; }
    public string? RoomNumber { get; init; }
    public int Capacity { get; init; }
    public decimal BaseNightlyPrice { get; init; }
}
