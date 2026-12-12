using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Domain.Entities;
using UserService.Api.Domain.Entities.Enum;

namespace UserService.Api.Application.Services.Mapping;

public class UserMapping
{
    public static UserEntity ToEntity(RegisterRequest request)
    {
        return new UserEntity
        {
            Name = request.Name,
            Email = request.Email,
            Password = string.Empty,
            Role = Role.Admin,
            BirthDate = request.BirthDate,
            IsBlocked = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public static UserResponse ToResponse(UserEntity entity)
    {
        return new UserResponse()
        {
            Id = entity.Id,
            Name = entity.Name,
            Email = entity.Email,
            BirthDate = entity.BirthDate,
            Role = entity.Role,
            IsBlocked = entity.IsBlocked
        };
    }
}