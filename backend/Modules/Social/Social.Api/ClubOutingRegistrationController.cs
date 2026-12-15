using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.ClubOutingRegistration;

namespace Social.Api;

[ApiController]
[Route("api/social/clubs")]
[Authorize]
public sealed class ClubOutingRegistrationController : ControllerBase
{
    private readonly ClubOutingRegistrationService _registrationService;
    private readonly ClubOutingRegistrationQueries _registrationQueries;

    public ClubOutingRegistrationController(
        ClubOutingRegistrationService registrationService,
        ClubOutingRegistrationQueries registrationQueries)
    {
        _registrationService = registrationService;
        _registrationQueries = registrationQueries;
    }

    [HttpGet("outings/{outingId:guid}")]
    public async Task<ActionResult<ClubOutingDetailsDto>> GetOuting(Guid outingId)
    {
        return await _registrationQueries.GetOutingAsync(outingId, User.GetUserId());
    }

    [HttpPost("outings/{outingId:guid}/register")]
    [Authorize(Roles = "explorer")]
    public async Task<ActionResult> Register(Guid outingId)
    {
        await _registrationService.RegisterAsync(outingId, User.GetUserId());
        return NoContent();
    }

    [HttpPost("outings/{outingId:guid}/unregister")]
    [Authorize(Roles = "explorer")]
    public async Task<ActionResult> Unregister(Guid outingId)
    {
        await _registrationService.UnregisterAsync(outingId, User.GetUserId());
        return NoContent();
    }
}
