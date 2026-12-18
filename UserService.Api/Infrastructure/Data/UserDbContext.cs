using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain.Entities;
using UserService.Api.Infrastructure.Data.Configurations;

namespace UserService.Api.Infrastructure.Data;

public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<RefreshTokenEntity> RefreshToken { get; set; }
    public DbSet<UserFavoriteCategoriesEntity> UserFavoriteCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConfigureUser).Assembly);
    }
}