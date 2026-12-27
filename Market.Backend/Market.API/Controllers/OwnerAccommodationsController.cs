using Market.Application.Modules.Accommodations.Commands.Update;
using Market.Application.Modules.Accommodations.Commands.CreateDraft;
using Market.Application.Modules.Accommodations.Queries;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Authorize(Policy = PolicyNames.AccommodationOwner)]
[Route("api/owner/accommodations")]
public sealed class OwnerAccommodationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<OwnerAccommodationDto>> List(
        [FromQuery] ListOwnerAccommodationsQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("{id:int}")]
    public Task<OwnerAccommodationDetailsDto> GetById(int id, CancellationToken ct)
        => sender.Send(new GetOwnerAccommodationQuery(id), ct);

    [HttpGet("lookups")]
    public Task<AccommodationLookupsDto> GetLookups(CancellationToken ct)
        => sender.Send(new GetAccommodationLookupsQuery(), ct);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateAccommodationCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> CreateDraft(CreateAccommodationDraftCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }
}
