using ArchForge.Core.CrossCuttingConcerns.Exception.Types;
using ArchForge.Core.Security.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class BaseController : ControllerBase
{
    protected IMediator Mediator =>
        _mediator ??=
            HttpContext.RequestServices.GetService<IMediator>()
            ?? throw new InvalidOperationException("IMediator cannot be retrieved from request services.");

    private IMediator? _mediator;

    protected string GetIpAddress()
    {
        if (Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor))
            return forwardedFor.ToString();

        return HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString()
            ?? throw new InvalidOperationException("IP address cannot be retrieved from request.");
    }


    protected long GetUserIdFromRequest()
    {
        string? userIdClaim = HttpContext.User.GetIdClaim();
        if (string.IsNullOrEmpty(userIdClaim))
            throw new AuthorizationException("You are not authenticated.");

        if (!long.TryParse(userIdClaim, out long userId))
            throw new InvalidOperationException("Invalid user ID format in the claim.");

        return userId;
    }
}
