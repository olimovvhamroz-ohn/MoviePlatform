using MagicOnion;
using UserService.Contracts.DTOs;

namespace UserService.Contracts.Contracts;

public interface IUserGrpcService : IService<IUserGrpcService>
{
    UnaryResult<UserDto?> GetUserByIdAsync(long userId);
    
    UnaryResult<List<UserFavoriteCategoryUserDto>>
        GetUsersByFavoriteCategoryAsync(long categoryId);
}