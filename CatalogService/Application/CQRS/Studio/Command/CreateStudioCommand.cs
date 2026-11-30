using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Studio.Command;

public record CreateStudioCommand(StudioRequest Studio) : IRequest<StudioResponse>;

public class CreateStudioCommandHandler(
    ApplicationContext context,
    ILogger<CreateStudioCommandHandler> logger) : IRequestHandler<CreateStudioCommand, StudioResponse>
{
    public async Task<StudioResponse> Handle(CreateStudioCommand request, CancellationToken cancellationToken)
    {
       
        var isDuplicate = await context.Studios.AnyAsync(
            x => x.Name.ToLower() == request.Studio.Name.ToLower(), cancellationToken);

        if (isDuplicate)
        {
            throw new ResourceIsAlreadyExistException("Studio with this name already exists");
        }

        var studio = StudioMapping.ToEntity(request.Studio);
        context.Studios.Add(studio);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Studio {Id} created", studio.Id);

        return StudioMapping.ToResponse(studio);    }
}