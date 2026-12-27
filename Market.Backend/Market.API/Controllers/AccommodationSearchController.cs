using Market.Application.Modules.Accommodations.Queries.Search;

namespace Market.API.Controllers
{
    [ApiController]
    [Route("api/accommodations")]

    public class AccommodationSearchController(ISender sender) : ControllerBase
    {
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<PageResult<SearchAccommodationsQueryDto>> Search([FromQuery] SearchAccommodationsQuery query, CancellationToken cancellationToken)
        {
            return await sender.Send(query, cancellationToken);
        }
    }
}
