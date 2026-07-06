using FluentValidation;

namespace NovelPlatform.Application.Features.Novels.Commands.CreateNovel
{
    public class CreateNovelCommandValidator : AbstractValidator<CreateNovelCommand>
    {
        public CreateNovelCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Tiêu đề không được để trống.")
                .MaximumLength(500).WithMessage("Tiêu đề không được vượt quá 500 ký tự.");
            
            RuleFor(x => x.Description)
                .MaximumLength(4000).WithMessage("Giới thiệu truyện không được vượt quá 4000 ký tự.");
        }
    }
}
