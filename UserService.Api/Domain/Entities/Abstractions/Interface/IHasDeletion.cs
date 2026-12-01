namespace UserService.Api.Domain.Entities.Abstractions.Interface;

public interface IHasDeletion
{
    bool IsDeleted { get; set; }
}