using UserService.Api.Domain.Entities.Abstractions.Interface;

namespace UserService.Api.Domain.Entities;

public class BaseEntity : IHasCreation, IHasModification, IHasDeletion
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}