using EngagementService.Api.Domain.Entities.Abstractions;

namespace EngagementService.Api.Domain.Entities;

public class BaseEntity : IHasCreation, IHasModification, IHasDeletion
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
