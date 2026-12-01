namespace MoviePlatform.Domain.Entities.Abstractions.Interface;

public interface IHasModification
{
    DateTime UpdatedAt { get; set; }
}