using Exploration.Application;
using Exploration.Application.TourReviewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Api.Images;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours/{tourId:guid}/reviews")]
[Authorize]
public sealed class TourReviewingController : ControllerBase
{
    private readonly TourReviewingService _reviewingService;
    private readonly TourReviewingQueries _reviewingQueries;

    public TourReviewingController(
        TourReviewingService reviewingService,
        TourReviewingQueries reviewingQueries)
    {
        _reviewingService = reviewingService;
        _reviewingQueries = reviewingQueries;
    }

    // Open to anyone who may see the tour's detail page, so it carries no role, unlike the explorer's own review below.
    [HttpGet]
    public async Task<ActionResult<TourReviewsDto>> GetTourReviews(Guid tourId,
        [FromQuery] ReviewSortCriterion sortBy = ReviewSortCriterion.Date,
        [FromQuery] ReviewSortDirection direction = ReviewSortDirection.Descending)
    {
        return await _reviewingQueries.GetTourReviewsAsync(tourId, sortBy, direction);
    }

    // The review and the unmet condition come wrapped in MyReviewDto, so that "nothing yet" is a 200 and not a 204.
    [HttpGet("mine")]
    [Authorize(Roles = "explorer")]
    public async Task<ActionResult<MyReviewDto>> GetMine(Guid tourId)
    {
        return await _reviewingQueries.GetMyReviewAsync(tourId, User.GetUserId());
    }

    // Multipart form: the DTO's fields and the image files travel side by side.
    [HttpPost("mine")]
    [Authorize(Roles = "explorer")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBytes)]
    public async Task<ActionResult<Guid>> Write(Guid tourId, [FromForm] SaveReviewDto dto, List<IFormFile> images)
    {
        return await _reviewingService.WriteReviewAsync(tourId, User.GetUserId(), dto, await ReadImagesAsync(images));
    }

    // Without new files the review keeps its current images; new files replace all of them.
    [HttpPut("mine")]
    [Authorize(Roles = "explorer")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBytes)]
    public async Task<ActionResult> Edit(Guid tourId, [FromForm] SaveReviewDto dto, List<IFormFile> images)
    {
        await _reviewingService.EditReviewAsync(tourId, User.GetUserId(), dto, await ReadImagesAsync(images));
        return NoContent();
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
