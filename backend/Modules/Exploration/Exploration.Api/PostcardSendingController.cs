using Exploration.Application;
using Exploration.Application.PostcardSending;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Api.Images;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/postcards")]
[Authorize(Roles = "explorer")]
public sealed class PostcardSendingController : ControllerBase
{
    private readonly PostcardSendingService _sendingService;
    private readonly PostcardSendingQueries _sendingQueries;

    public PostcardSendingController(
        PostcardSendingService sendingService,
        PostcardSendingQueries sendingQueries)
    {
        _sendingService = sendingService;
        _sendingQueries = sendingQueries;
    }

    [HttpGet("tours/{tourId:guid}/key-points/{keyPointId:guid}/draft")]
    public async Task<ActionResult<PostcardDraftDto>> GetPostcardDraft(Guid tourId, Guid keyPointId)
    {
        return await _sendingQueries.GetPostcardDraftAsync(tourId, keyPointId, User.GetUserId());
    }

    // Multipart form: the DTO's fields and the optional photo travel side by side.
    [HttpPost("tours/{tourId:guid}/key-points/{keyPointId:guid}")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBytes)]
    public async Task<ActionResult<Guid>> CreatePostcard(Guid tourId, Guid keyPointId, [FromForm] CreatePostcardDto dto, IFormFile? photo)
    {
        return await _sendingService.CreatePostcardAsync(tourId, keyPointId, User.GetUserId(), dto, await ReadPhotoAsync(photo));
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyPostcardDto>>> GetMyPostcards()
    {
        return await _sendingQueries.GetMyPostcardsAsync(User.GetUserId());
    }

    // Open without sign-in: the recipient has only the link, which carries the postcard's ID.
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<PostcardDto>> GetPostcard(Guid id)
    {
        return await _sendingQueries.GetPostcardAsync(id);
    }

    // Open without sign-in, like the postcard itself. A signed-in viewer is passed on, because the maker's own opening does not count.
    [HttpPost("{id:guid}/open")]
    [AllowAnonymous]
    public async Task<ActionResult> RecordOpening(Guid id)
    {
        await _sendingService.RecordOpeningAsync(id, GetViewerId());
        return NoContent();
    }

    // GetUserId throws without a signed-in user, who is an ordinary viewer of a postcard.
    private Guid? GetViewerId()
    {
        return User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
    }

    // Part of binding the request: the uploaded file is read and copied into the module's own DTO.
    private static async Task<ImageUploadDto?> ReadPhotoAsync(IFormFile? file)
    {
        if (file is null)
        {
            return null;
        }

        var uploaded = await ImageUploadReader.ReadAsync(file);
        return new ImageUploadDto(uploaded.FileName, uploaded.Content, uploaded.Width, uploaded.Height);
    }
}
