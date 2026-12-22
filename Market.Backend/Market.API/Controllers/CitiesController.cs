using Market.Application.Modules.Locations.Cities.Queries.List;

namespace Market.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CitiesController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<PageResult<ListCitiesQueryDto>> List([FromQuery] ListCitiesQuery query, CancellationToken cancellationToken)
        {
            return await sender.Send(query, cancellationToken);
        }
    }
    
}
