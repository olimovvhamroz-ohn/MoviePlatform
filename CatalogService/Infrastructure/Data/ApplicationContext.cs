using Microsoft.EntityFrameworkCore;
using MoviePlatform.Domain.Entities;
using MoviePlatform.Infrastructure.Data.Configurations;

namespace MoviePlatform.Infrastructure.Data;

public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
{
    public DbSet<MovieEntity> Movies { get; set; }
    public DbSet<ActorEntity> Actors { get; set; }
    public DbSet<StudioEntity> Studios { get; set; }
    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<CartEntity> Carts { get; set; }
    
    public DbSet<PurchaseEntity> Purchase { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConfigureMovie).Assembly);
    }
}