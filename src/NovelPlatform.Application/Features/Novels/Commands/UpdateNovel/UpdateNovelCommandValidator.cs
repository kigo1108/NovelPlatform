using FluentValidation;

namespace NovelPlatform.Application.Features.Novels.Commands.UpdateNovel
{
    public class UpdateNovelCommandValidator : AbstractValidator<UpdateNovelCommand>
    {
        public UpdateNovelCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Tiêu đề không được để trống khi cập nhật.")
                .MaximumLength(500).WithMessage("Tiêu đề không được vượt quá 500 kí tự.")
                .When(x => x.Title != null);
            
            RuleFor(x => x.Description)
                .MaximumLength(4000).WithMessage("Giới thiệu truyện không được vượt quá 4000 kí tự.");
        }
    }
}
