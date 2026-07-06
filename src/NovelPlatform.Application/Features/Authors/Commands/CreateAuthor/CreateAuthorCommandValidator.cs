using FluentValidation;

namespace NovelPlatform.Application.Features.Authors.Commands.CreateAuthor
{
    public class CreateAuthorCommandValidator : AbstractValidator<CreateAuthorCommand>
    {
        public CreateAuthorCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên tác giả không được để trống.")
                .MaximumLength(255).WithMessage("Tên tác giả không được vượt quá 255 ký tự.");

            RuleFor(x => x.Description)
                .MaximumLength(4000).WithMessage("Mô tả tác giả không được vượt quá 4000 ký tự.");
        }
    }
}
