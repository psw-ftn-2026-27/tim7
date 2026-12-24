using Identity.Core.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Identity.Api;

[ApiController]
[Route("api/identity/profile")]
[Authorize]
public sealed class ProfileController : ControllerBase
{
    private readonly ProfileService _profileService;
    private readonly ProfileQueries _profileQueries;

    public ProfileController(ProfileService profileService, ProfileQueries profileQueries)
    {
        _profileService = profileService;
        _profileQueries = profileQueries;
    }

    [HttpGet]
    public async Task<ActionResult<ProfileDto>> GetMyProfile()
    {
        return await _profileQueries.GetMyProfileAsync(User.GetUserId());
    }

    [HttpPut]
    public async Task<ActionResult> UpdateProfile(UpdateProfileDto dto)
    {
        await _profileService.UpdateProfileAsync(User.GetUserId(), dto);
        return NoContent();
    }
}
