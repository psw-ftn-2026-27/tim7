using Identity.Core;
using Identity.Core.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api;

[ApiController]
[Route("api/identity")]
public sealed class IdentityController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenFactory _tokenFactory;

    public IdentityController(UserManager<ApplicationUser> userManager, JwtTokenFactory tokenFactory)
    {
        _userManager = userManager;
        _tokenFactory = tokenFactory;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AccessTokenDto>> Register(RegisterDto dto)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var user = new ApplicationUser(dto.Email, dto.FirstName, dto.LastName,
            new BirthDate(dto.BirthDate, today), new City(dto.City));

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            // The e-mail is also the username, so a taken e-mail is reported once, as a taken e-mail.
            var reasons = string.Join(" ", result.Errors
                .Where(error => error.Code != nameof(IdentityErrorDescriber.DuplicateUserName))
                .Select(error => error.Description));
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: reasons);
        }

        await _userManager.AddToRoleAsync(user, "explorer");

        return new AccessTokenDto(_tokenFactory.CreateToken(user, await _userManager.GetRolesAsync(user)));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AccessTokenDto>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.");
        }

        return new AccessTokenDto(_tokenFactory.CreateToken(user, await _userManager.GetRolesAsync(user)));
    }
}
