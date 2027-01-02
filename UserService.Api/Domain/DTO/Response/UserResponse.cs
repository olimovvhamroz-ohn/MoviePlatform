using UserService.Api.Domain.Entities.Enum;

namespace UserService.Api.Domain.DTO.Response;

public class UserResponse
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string PhoneNumber { get; set; }
    public required DateOnly BirthDate { get; set; }
    public Role Role { get; set; }
    public bool IsBlocked { get; set; }
}