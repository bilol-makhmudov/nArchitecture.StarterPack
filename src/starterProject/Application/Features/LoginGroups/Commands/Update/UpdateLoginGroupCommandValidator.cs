using FluentValidation;

namespace Application.Features.LoginGroups.Commands.Update;
public class UpdateLoginGroupCommandValidator : AbstractValidator<UpdateLoginGroupCommand>
{
    public UpdateLoginGroupCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty().InclusiveBetween(1, int.MaxValue);
        RuleFor(c => c.Name).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Description).NotEmpty().MaximumLength(255);
        RuleFor(c => c.LogOutTimeParameter).NotEmpty().InclusiveBetween(1, int.MaxValue);
        RuleFor(c => c.AssignedAppPermissionIds).Must(ids => ids == null || ids.Distinct().Count() == ids.Count());
        RuleFor(rt => rt.IsActive).NotEmpty();
    }
}
