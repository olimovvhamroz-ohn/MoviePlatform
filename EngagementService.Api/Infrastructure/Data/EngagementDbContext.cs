using EngagementService.Api.Domain.Entities;
using EngagementService.Api.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Infrastructure.Data;

public class EngagementDbContext(
    DbContextOptions<EngagementDbContext> options)
    : DbContext(options)
{
    public DbSet<ReviewEntity> Reviews => Set<ReviewEntity>();
    public DbSet<FavoriteEntity> Favorites => Set<FavoriteEntity>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FavoriteConfigurate).Assembly);
    }
}