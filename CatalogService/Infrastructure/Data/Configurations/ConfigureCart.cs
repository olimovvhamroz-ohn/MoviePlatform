using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Infrastructure.Data.Configurations;

public class ConfigureCart : IEntityTypeConfiguration<CartEntity>
{
    public void Configure(EntityTypeBuilder<CartEntity> builder)
    {
        builder.ToTable("carts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.MovieId)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.MovieId })
            .IsUnique();
    }
}