using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;
using Social.Application.BlogReading;
using Social.Application.Blogs;

namespace Social.Api;

[ApiController]
[Route("api/social/blogs")]
[Authorize]
public sealed class BlogReadingController : ControllerBase
{
    private readonly BlogReadingQueries _readingQueries;

    public BlogReadingController(BlogReadingQueries readingQueries)
    {
        _readingQueries = readingQueries;
    }

    [HttpGet("visible")]
    public async Task<ActionResult<PageResult<BlogListItemDto>>> GetVisible(
        [FromQuery] BlogFilterDto filter, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _readingQueries.GetVisibleAsync(filter, User.GetUserId(), page, pageSize);
    }

    [HttpGet("by-city")]
    public async Task<ActionResult<PageResult<BlogListItemDto>>> GetByCity(
        [FromQuery] string city, [FromQuery] BlogFilterDto filter, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _readingQueries.GetByCityAsync(city, filter, User.GetUserId(), page, pageSize);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BlogDto>> GetById(Guid id)
    {
        return await _readingQueries.GetByIdAsync(id, User.GetUserId());
    }
}
