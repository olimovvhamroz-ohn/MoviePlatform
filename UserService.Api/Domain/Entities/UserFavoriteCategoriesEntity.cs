namespace UserService.Api.Domain.Entities;

public class UserFavoriteCategoriesEntity : BaseEntity
{
    public long UserId { get; set; }
    public long CategoryId { get; set; }
}