namespace UserService.Api.Domain.Entities.Abstractions.Interface;

public interface IHasCreation
{
    DateTime CreatedAt { get; set; }
}