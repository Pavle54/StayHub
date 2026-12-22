using Market.Application.Modules.Locations.Countries.Queries.List;

namespace Market.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CountriesController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<List<ListCountriesQueryDto>> List(CancellationToken cancellationToken)
        {
            return await sender.Send(new ListCountriesQuery(), cancellationToken);
        }
    }

    
}
