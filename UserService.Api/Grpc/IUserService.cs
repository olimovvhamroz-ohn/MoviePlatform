using MagicOnion;
using UserService.Contracts.DTOs;

namespace UserService.Api.Grpc;

public interface IUserService:IService<IUserService>{
    UnaryResult<UserDto?> GetUserById(long id);
}