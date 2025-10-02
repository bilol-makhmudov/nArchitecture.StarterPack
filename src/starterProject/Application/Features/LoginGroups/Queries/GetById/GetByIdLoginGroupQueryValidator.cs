using FluentValidation;

namespace Application.Features.LoginGroups.Queries.GetById;
public class GetByIdLoginGroupQueryValidator : AbstractValidator<GetByIdLoginGroupQuery>
{
    public GetByIdLoginGroupQueryValidator()
    {
        RuleFor(a => a.Id).NotEmpty().InclusiveBetween(1, int.MaxValue);
    }
}
