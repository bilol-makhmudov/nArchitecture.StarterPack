using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.RevokeToken;
using ArchForge.Core.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class AuthController : BaseController
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserForLoginDto userForLoginDto)
    {
        LoginCommand loginCommand = new() { UserForLoginDto = userForLoginDto, IpAddress = GetIpAddress() };
        LoggedResponse result = await Mediator.Send(loginCommand);
        return Ok(result);
    }

    [HttpPost("revoke-token")]
    public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenCommand request)
    {
        request.IpAddress = GetIpAddress();
        RevokedTokenResponse result =  await Mediator.Send(request);

        return Ok(result);
    }

}
