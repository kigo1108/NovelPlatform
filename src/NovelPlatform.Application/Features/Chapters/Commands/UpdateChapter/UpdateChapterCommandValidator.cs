using FluentValidation;

namespace NovelPlatform.Application.Features.Chapters.Commands.UpdateChapter
{
    public class UpdateChapterCommandValidator : AbstractValidator<UpdateChapterCommand>
    {
        public UpdateChapterCommandValidator()
        {
            RuleFor(x => x.NovelId).NotEmpty().WithMessage("NovelId không được để trống.");
            RuleFor(x => x.ChapterId).NotEmpty().WithMessage("ChapterId không được để trống.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Tiêu đề chương không được để trống.")
                .MaximumLength(500).WithMessage("Tiêu đề không được phép quá 500 ký tự.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Giá chương không được âm.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Nội dung chương không được để trống khi cập nhật.")
                .When(x => x.Content != null);
        }
    }
}
