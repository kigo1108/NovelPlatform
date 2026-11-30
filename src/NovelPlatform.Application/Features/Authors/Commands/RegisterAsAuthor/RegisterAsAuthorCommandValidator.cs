using FluentValidation;

namespace NovelPlatform.Application.Features.Authors.Commands.RegisterAsAuthor
{
    public class RegisterAsAuthorCommandValidator : AbstractValidator<RegisterAsAuthorCommand>
    {
        public RegisterAsAuthorCommandValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(255).WithMessage("Tên tác giả không được vượt quá 255 ký tự.")
                .When(x => !string.IsNullOrWhiteSpace(x.Name));

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Giới thiệu bản thân không được vượt quá 1000 ký tự.");
        }
    }
}
