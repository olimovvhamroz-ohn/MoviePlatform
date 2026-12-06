using EngagementService.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EngagementService.Api.Infrastructure.Data.Configurations;

public class WatchlistConfiguration : IEntityTypeConfiguration<WatchlistEntity>
{
    public void Configure(EntityTypeBuilder<WatchlistEntity> builder)
    {
        builder.ToTable("watchlist");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId).IsRequired();

        builder.Property(x => x.MovieId).IsRequired();

        builder.HasIndex(x => new { x.UserId, x.MovieId })
            .IsUnique()
            .HasFilter(DbConstants.NotDeletedFilter);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
