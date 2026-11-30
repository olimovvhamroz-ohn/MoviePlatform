namespace EngagementService.Api.Domain.Entities.Abstractions;

public interface IHasModification
{
    DateTime UpdatedAt { get; set; }

}