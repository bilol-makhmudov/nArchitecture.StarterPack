using FluentValidation;

namespace Application.Features.LoginGroups.Commands.Delete;
public class DeleteLoginGroupCommandValidator : AbstractValidator<DeleteLoginGroupCommand>
{
    public DeleteLoginGroupCommandValidator()
    {
        RuleFor(a => a.Id).NotEmpty().InclusiveBetween(1, int.MaxValue);
    }
}
