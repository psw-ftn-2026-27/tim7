using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Application.PreparedTourBlogs;
using Social.Domain.PreparedTourBlogs;

namespace Social.Application.TourBlogPreparation;

public sealed class TourBlogPreparationQueries
{
    private readonly IPreparedTourBlogReadRepository _preparedBlogReadRepository;
    private readonly IExplorationApi _explorationApi;

    public TourBlogPreparationQueries(
        IPreparedTourBlogReadRepository preparedBlogReadRepository,
        IExplorationApi explorationApi)
    {
        _preparedBlogReadRepository = preparedBlogReadRepository;
        _explorationApi = explorationApi;
    }

    // Every completed execution has a waiting blog until it is published, whether or not the blog is stored yet (P1).
    public async Task<List<WaitingTourBlogDto>> GetWaitingAsync(Guid authorId)
    {
        var completedExecutions = await _explorationApi.GetCompletedTourExecutionsAsync(authorId);
        var publishedExecutionIds = await _preparedBlogReadRepository.GetPublishedTourExecutionIdsAsync(authorId);

        return completedExecutions
            .Where(execution => !publishedExecutionIds.Contains(execution.TourExecutionId))
            .Select(execution => new WaitingTourBlogDto(execution.TourExecutionId, execution.TourName, execution.CompletedAt))
            .ToList();
    }

    public async Task<PreparedTourBlogDto> GetByExecutionAsync(Guid tourExecutionId, Guid authorId)
    {
        var stored = await _preparedBlogReadRepository.GetByTourExecutionAsync(tourExecutionId);
        if (stored is null)
        {
            return await ComposeAsync(tourExecutionId, authorId);
        }
        if (stored.AuthorId != authorId)
        {
            throw new NotFoundException($"Prepared blog of tour execution {tourExecutionId} does not exist.");
        }
        return stored;
    }

    // The view of a prepared blog that is not stored yet, exactly as its first change will store it.
    private async Task<PreparedTourBlogDto> ComposeAsync(Guid tourExecutionId, Guid authorId)
    {
        var completedExecutions = await _explorationApi.GetCompletedTourExecutionsAsync(authorId);
        var execution = completedExecutions.FirstOrDefault(execution => execution.TourExecutionId == tourExecutionId)
            ?? throw new NotFoundException($"Prepared blog of tour execution {tourExecutionId} does not exist.");
        var keyPoints = await _explorationApi.GetVisitedKeyPointsAsync(tourExecutionId);

        var sections = keyPoints
            .Select(keyPoint => new TourBlogSectionDto(
                keyPoint.KeyPointId,
                keyPoint.Name,
                new KeyPointLocationDto(keyPoint.Latitude, keyPoint.Longitude),
                null,
                []))
            .ToList();

        return new PreparedTourBlogDto(
            tourExecutionId, execution.TourId, authorId, execution.TourName, PreparedTourBlogStatus.Waiting, [], sections);
    }
}
