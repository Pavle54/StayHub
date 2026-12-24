using Market.Application.Modules.Accommodations.Queries;

namespace Market.API.Controllers;

[ApiController]
[Route("api/accommodations/catalog")]
public sealed class AccommodationCatalogController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public Task<AccommodationCatalogDto> Get(CancellationToken ct)
        => sender.Send(new GetAccommodationCatalogQuery(), ct);
}
