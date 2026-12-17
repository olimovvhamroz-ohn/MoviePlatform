namespace UserService.Api.Domain.DTO.Request;

public class UserFavoriteCategoriesRequest
{
    public List<long> CategoryIds { get; set; } = new();
}