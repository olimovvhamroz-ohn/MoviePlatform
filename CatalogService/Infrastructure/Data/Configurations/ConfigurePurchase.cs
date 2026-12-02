using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Infrastructure.Data.Configurations;

public class ConfigurePurchase: IEntityTypeConfiguration<PurchaseEntity>
{
    public void Configure(EntityTypeBuilder<PurchaseEntity> builder)
    {
        builder.ToTable("purchases");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.PurchaseDate)
            .IsRequired();

        builder.Property(x => x.ExpirationDate);

        builder.HasIndex(x => x.UserId);

        builder.HasIndex(x => x.MovieId);
    }
}