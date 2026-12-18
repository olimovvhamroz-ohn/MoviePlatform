namespace Catalog.Contracts.Messages;


public record MovieCreatedEvent(
    long MovieId,
    string Title,
    long CategoryId
);