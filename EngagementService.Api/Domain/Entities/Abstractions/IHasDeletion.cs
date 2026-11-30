namespace EngagementService.Api.Domain.Entities.Abstractions;

public interface IHasDeletion
{
    bool IsDeleted { get; set; }

}