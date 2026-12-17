namespace UserService.Api.Domain.DTO.Response;

public record UserFavoriteCategoryUserResponse(
    long UserId,
    string Email
);