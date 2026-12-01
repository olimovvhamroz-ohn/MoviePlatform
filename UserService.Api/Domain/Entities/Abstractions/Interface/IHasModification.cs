namespace UserService.Api.Domain.Entities.Abstractions.Interface;

public interface IHasModification
{
    DateTime UpdatedAt { get; set; }
}