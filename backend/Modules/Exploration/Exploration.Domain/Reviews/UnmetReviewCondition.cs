namespace Exploration.Domain.Reviews;

// The first condition a tourist does not meet to write or edit a review of a tour.
public enum UnmetReviewCondition
{
    TourNotPurchased,
    NotEnoughKeyPointsCompleted,
    LastActivityTooLongAgo
}
