using Exploration.Domain.Narrations;

namespace Exploration.Application.NarrationAuthoring;

public sealed record KeyPointRecordingDto(Guid KeyPointId, RecordingState State, bool DescriptionTooLong);
