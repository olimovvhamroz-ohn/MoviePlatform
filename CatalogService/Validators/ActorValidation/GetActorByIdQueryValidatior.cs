using FluentValidation;
using MoviePlatform.Application.CQRS.Actor.Query;

namespace MoviePlatform.Validators.ActorValidation;

public class GetActorByIdQueryValidatior:AbstractValidator<GetActorByIdQuery>
{
    public GetActorByIdQueryValidatior()
    {
        RuleFor(x => x.Id).GreaterThan(0);

    }
}