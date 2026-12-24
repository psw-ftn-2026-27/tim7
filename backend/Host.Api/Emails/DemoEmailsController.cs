using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain.Emails;
using Shared.Infrastructure.Emails;

namespace Host.Api.Emails;

// Development only: shows e-mail sending through Scalar, Mailpit and the server log.
// Internal, so MVC does not find it by itself; AddDemoEmailsController adds it in development.
[ApiController]
[Route("api/platform/emails/demo")]
[Authorize(Roles = "administrator")]
internal sealed class DemoEmailsController : ControllerBase
{
    private static readonly EmailTemplate GatheringTemplate = new(
        "Okupljanje ekipe {TeamName}",
        "Zdravo,\n\nekipa {TeamName} se okuplja {GatheringAt}.\n\nVidimo se!");

    private readonly EmailSender _emailSender;

    public DemoEmailsController(EmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    // Only the given values go into the data, so leaving one out shows the immediate rejection (P3).
    [HttpPost]
    public async Task<ActionResult> Send(
        [FromQuery] string recipient, [FromQuery] string? teamName, [FromQuery] string? gatheringAt)
    {
        var data = new Dictionary<string, string>();
        if (teamName is not null)
        {
            data["TeamName"] = teamName;
        }
        if (gatheringAt is not null)
        {
            data["GatheringAt"] = gatheringAt;
        }

        await _emailSender.SendAsync(recipient, GatheringTemplate, data);
        return NoContent();
    }
}
