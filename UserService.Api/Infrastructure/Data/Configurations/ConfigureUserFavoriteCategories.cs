using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Api.Domain.Entities;

namespace UserService.Api.Infrastructure.Data.Configurations;

public class ConfigureUserFavoriteCategories
    : IEntityTypeConfiguration<UserFavoriteCategoriesEntity>
{
    public void Configure(
        EntityTypeBuilder<UserFavoriteCategoriesEntity> builder)
    {
        builder.ToTable("FavoriteCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.CategoryId)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.CategoryId })
            .IsUnique();

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}