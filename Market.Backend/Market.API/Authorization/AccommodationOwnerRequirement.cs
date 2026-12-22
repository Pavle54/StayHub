using Market.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Market.API.Authorization;

public sealed class AccommodationOwnerRequirement : IAuthorizationRequirement;

internal sealed class AccommodationOwnerAuthorizationHandler(IAppCurrentUser currentUser, IAppDbContext db)
    : AuthorizationHandler<AccommodationOwnerRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AccommodationOwnerRequirement requirement)
    {
        if (currentUser.UserId is not int userId) return;

        var ct = context.Resource is HttpContext httpContext ? httpContext.RequestAborted : default;
        if (await db.Users.AnyAsync(user => user.Id == userId && user.IsEnabled && user.IsAccommodationOwner, ct))
            context.Succeed(requirement);
    }
}
