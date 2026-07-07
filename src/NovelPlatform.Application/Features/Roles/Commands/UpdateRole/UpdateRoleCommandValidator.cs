using FluentValidation;

namespace NovelPlatform.Application.Features.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id Role không được để trống.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên Role không được để trống.")
                .MaximumLength(100).WithMessage("Tên Role không được vượt quá 100 ký tự.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Mô tả không được vượt quá 500 ký tự.");
        }
    }
}
