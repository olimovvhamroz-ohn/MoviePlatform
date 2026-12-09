namespace Catalog.Contracts.Messages;

public record MovieRatingChanged(long MovieId, decimal AverageRating, int ReviewsCount);