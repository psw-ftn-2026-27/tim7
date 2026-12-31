using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Api.Images;
using Social.Application.Blogs;
using Social.Application.TourBlogPreparation;

namespace Social.Api;

[ApiController]
[Route("api/social/tour-blogs")]
[Authorize(Roles = "explorer")]
public sealed class TourBlogPreparationController : ControllerBase
{
    private readonly TourBlogPreparationService _preparationService;
    private readonly TourBlogPreparationQueries _preparationQueries;

    public TourBlogPreparationController(
        TourBlogPreparationService preparationService,
        TourBlogPreparationQueries preparationQueries)
    {
        _preparationService = preparationService;
        _preparationQueries = preparationQueries;
    }

    [HttpGet("waiting")]
    public async Task<ActionResult<List<WaitingTourBlogDto>>> GetWaiting()
    {
        return await _preparationQueries.GetWaitingAsync(User.GetUserId());
    }

    [HttpGet("{tourExecutionId:guid}")]
    public async Task<ActionResult<PreparedTourBlogDto>> GetByExecution(Guid tourExecutionId)
    {
        return await _preparationQueries.GetByExecutionAsync(tourExecutionId, User.GetUserId());
    }

    [HttpPut("{tourExecutionId:guid}/title")]
    public async Task<ActionResult> Rename(Guid tourExecutionId, RenameTourBlogDto dto)
    {
        await _preparationService.RenameAsync(tourExecutionId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPost("{tourExecutionId:guid}/images")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBytes)]
    public async Task<ActionResult> AddImages(Guid tourExecutionId, List<IFormFile> images)
    {
        await _preparationService.AddImagesAsync(tourExecutionId, User.GetUserId(), await ReadImagesAsync(images));
        return NoContent();
    }

    [HttpPost("{tourExecutionId:guid}/images/place")]
    public async Task<ActionResult> PlaceImage(Guid tourExecutionId, PlaceImageDto dto)
    {
        await _preparationService.PlaceImageAsync(tourExecutionId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPost("{tourExecutionId:guid}/images/unplace")]
    public async Task<ActionResult> UnplaceImage(Guid tourExecutionId, UnplaceImageDto dto)
    {
        await _preparationService.UnplaceImageAsync(tourExecutionId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPut("{tourExecutionId:guid}/sections/{keyPointId:guid}/sentence")]
    public async Task<ActionResult> WriteSentence(Guid tourExecutionId, Guid keyPointId, WriteSentenceDto dto)
    {
        await _preparationService.WriteSentenceAsync(tourExecutionId, keyPointId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpDelete("{tourExecutionId:guid}/sections/{keyPointId:guid}")]
    public async Task<ActionResult> RemoveSection(Guid tourExecutionId, Guid keyPointId)
    {
        await _preparationService.RemoveSectionAsync(tourExecutionId, keyPointId, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{tourExecutionId:guid}/publish")]
    public async Task<ActionResult<Guid>> Publish(Guid tourExecutionId)
    {
        return await _preparationService.PublishAsync(tourExecutionId, User.GetUserId());
    }

    // Part of binding the request: each uploaded file is read and copied into the module's own DTO.
    private static async Task<List<ImageUploadDto>> ReadImagesAsync(List<IFormFile> files)
    {
        var images = new List<ImageUploadDto>();
        foreach (var file in files)
        {
            var uploaded = await ImageUploadReader.ReadAsync(file);
            images.Add(new ImageUploadDto(uploaded.FileName, uploaded.Content, uploaded.Width, uploaded.Height));
        }
        return images;
    }
}
