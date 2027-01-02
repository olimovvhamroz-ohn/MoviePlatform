namespace UserService.Api.Domain.DTO.Request;

public class UpdateUserRequest
{
    public  string? Name { get; set; }
    public string? PhoneNumber { get; set; }
    public DateOnly? BirthDate { get; set; }
}