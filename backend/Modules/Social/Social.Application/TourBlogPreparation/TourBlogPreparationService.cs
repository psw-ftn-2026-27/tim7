using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Shared.Domain.Images;
using Social.Application.Blogs;
using Social.Application.PreparedTourBlogs;
using Social.Domain.Blogs;
using Social.Domain.PreparedTourBlogs;

namespace Social.Application.TourBlogPreparation;

public sealed class TourBlogPreparationService
{
    private readonly IPreparedTourBlogRepository _preparedBlogRepository;
    private readonly IBlogRepository _blogRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IImageStore _imageStore;
    private readonly IUnitOfWork _unitOfWork;

    public TourBlogPreparationService(
        IPreparedTourBlogRepository preparedBlogRepository,
        IBlogRepository blogRepository,
        IExplorationApi explorationApi,
        IImageStore imageStore,
        IUnitOfWork unitOfWork)
    {
        _preparedBlogRepository = preparedBlogRepository;
        _blogRepository = blogRepository;
        _explorationApi = explorationApi;
        _imageStore = imageStore;
        _unitOfWork = unitOfWork;
    }

    public async Task RenameAsync(Guid tourExecutionId, Guid authorId, RenameTourBlogDto dto)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);

        preparedBlog.Rename(dto.Title);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AddImagesAsync(Guid tourExecutionId, Guid authorId, List<ImageUploadDto> images)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);
        var addresses = await SaveImagesAsync(images);

        preparedBlog.AddImages(addresses);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PlaceImageAsync(Guid tourExecutionId, Guid authorId, PlaceImageDto dto)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);

        preparedBlog.PlaceImage(dto.Address, dto.KeyPointId, dto.Position);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnplaceImageAsync(Guid tourExecutionId, Guid authorId, UnplaceImageDto dto)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);

        preparedBlog.UnplaceImage(dto.Address);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task WriteSentenceAsync(Guid tourExecutionId, Guid keyPointId, Guid authorId, WriteSentenceDto dto)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);

        preparedBlog.WriteSentence(keyPointId, dto.Sentence);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveSectionAsync(Guid tourExecutionId, Guid keyPointId, Guid authorId)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);

        preparedBlog.RemoveSection(keyPointId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Guid> PublishAsync(Guid tourExecutionId, Guid authorId)
    {
        var preparedBlog = await GetOrPrepareAsync(tourExecutionId, authorId);

        var blog = preparedBlog.Publish();
        _blogRepository.Add(blog);
        await _unitOfWork.SaveChangesAsync();

        return blog.Id;
    }

    // A prepared blog is stored with its first change, so until then every command starts from the visited key points.
    // Someone else's prepared blog does not exist for the caller (P4).
    private async Task<PreparedTourBlog> GetOrPrepareAsync(Guid tourExecutionId, Guid authorId)
    {
        var stored = await _preparedBlogRepository.GetByTourExecutionAsync(tourExecutionId);
        if (stored is null)
        {
            return await PrepareAsync(tourExecutionId, authorId);
        }
        if (stored.AuthorId != authorId)
        {
            throw new NotFoundException($"Prepared blog of tour execution {tourExecutionId} does not exist.");
        }
        return stored;
    }

    private async Task<PreparedTourBlog> PrepareAsync(Guid tourExecutionId, Guid authorId)
    {
        var completedExecutions = await _explorationApi.GetCompletedTourExecutionsAsync(authorId);
        var execution = completedExecutions.FirstOrDefault(execution => execution.TourExecutionId == tourExecutionId)
            ?? throw new NotFoundException($"Prepared blog of tour execution {tourExecutionId} does not exist.");
        var keyPoints = await _explorationApi.GetVisitedKeyPointsAsync(tourExecutionId);

        var sections = keyPoints
            .Select(keyPoint => new TourBlogSection(
                keyPoint.KeyPointId,
                keyPoint.Order,
                keyPoint.Name,
                new KeyPointLocation(keyPoint.Latitude, keyPoint.Longitude),
                keyPoint.IsPublic))
            .ToList();
        var preparedBlog = new PreparedTourBlog(authorId, tourExecutionId, execution.TourId, execution.TourName, sections);
        _preparedBlogRepository.Add(preparedBlog);

        return preparedBlog;
    }

    // ImageFile and ImageSelection check every image before anything is written to disk.
    // A file saved for a blog that the domain then rejects is removed later by the platform's image cleanup job.
    private async Task<List<string>> SaveImagesAsync(List<ImageUploadDto> uploads)
    {
        var files = uploads
            .Select(upload => new ImageFile(upload.FileName, upload.Content, upload.Width, upload.Height))
            .ToList();

        return await _imageStore.SaveAsync(new ImageSelection(files));
    }
}
