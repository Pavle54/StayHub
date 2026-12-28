using Market.Application.Modules.Companions.Commands.Create;
using Market.Application.Modules.Companions.Commands.Delete;
using Market.Application.Modules.Companions.Commands.Update;
using Market.Application.Modules.Companions.Queries;

namespace Market.API.Controllers

{
    [ApiController]
    [Route("api/companions")]
    public sealed class CompanionsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<PageResult<ListCompanionsQueryDto>> List([FromQuery] ListCompanionsQuery query, CancellationToken ct)
        {
            var result = await sender.Send(query, ct);
            return result;
        }
        [HttpGet("{id:int}")]
        public async Task<GetCompanionByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            var companion = await sender.Send(new GetCompanionByIdQuery { Id = id }, ct);
            return companion; // if NotFoundException -> 404 via middleware
        }
        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateCompanionCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, UpdateCompanionCommand command, CancellationToken ct)
        {
            command.Id = id;
            await sender.Send(command, ct);
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            await sender.Send(new DeleteCompanionCommand { Id = id }, ct);
            return NoContent();
        }
    }
}
