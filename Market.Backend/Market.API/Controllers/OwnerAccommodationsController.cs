using Market.Application.Modules.Accommodations.Commands.Publication;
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

    [HttpPost("{id:int}/publish")]
    public async Task<IActionResult> Publish(int id, CancellationToken ct)
    {
        await sender.Send(new ChangePublicationCommand(id, PublicationAction.Publish), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/withdraw")]
    public async Task<IActionResult> Withdraw(int id, CancellationToken ct)
    {
        await sender.Send(new ChangePublicationCommand(id, PublicationAction.Withdraw), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id, CancellationToken ct)
    {
        var status = await sender.Send(new ChangePublicationCommand(id, PublicationAction.Remove), ct);
        return Ok(new { archived = status.HasValue });
    }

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
