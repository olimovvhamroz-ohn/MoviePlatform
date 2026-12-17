using MessagePack;

namespace UserService.Contracts.DTOs;

[MessagePackObject]
public class UserFavoriteCategoryUserDto
{
    [Key(0)]
    public long UserId { get; set; }

    [Key(1)]
    public string Email { get; set; } = string.Empty;
}