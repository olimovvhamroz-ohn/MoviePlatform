namespace UserService.Api.Domain.DTO.Request;

public class ChangePasswordVerificationRequest
{
    public required string CurrentPassword { get; set; }
}