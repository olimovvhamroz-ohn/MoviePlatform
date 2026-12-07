using EngagementService.Api.Domain.Entities;
using Xunit;

namespace EngagementService.Api.Application.CQRS.Watchlist.Command;

public class AddToWatchlistTests
{
    [Fact]
    public void WatchlistEntity_ShouldSetProperties()
    {
        
        var watchlist = new WatchlistEntity
        {
            UserId = 10,
            MovieId = 5
        };

        Assert.Equal(10, watchlist.UserId);
        Assert.Equal(5, watchlist.MovieId);
    }
}