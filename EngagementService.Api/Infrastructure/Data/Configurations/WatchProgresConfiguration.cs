using EngagementService.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EngagementService.Api.Infrastructure.Data.Configurations;

public class WatchProgresConfiguration : IEntityTypeConfiguration<WatchProgresEntity>
{
    public void Configure(EntityTypeBuilder<WatchProgresEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.UserId, x.MovieId })
            .IsUnique();

        builder.Property(x => x.LastPosition)
            .IsRequired();
    }
}
