namespace UserService.Api.Domain.DTO.Request;

public class VerifyPasswordChangeCodeRequest
{
    public required string VerificationCode { get; set; }
    public required string NewPassword { get; set; }
}