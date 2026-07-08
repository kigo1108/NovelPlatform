using FluentValidation;

namespace NovelPlatform.Application.Features.Chapters.Commands.CreateChapter
{
    public class CreateChapterCommandValidator : AbstractValidator<CreateChapterCommand>
    {
        public CreateChapterCommandValidator()
        {
            RuleFor(x =>x.NovelId).NotEmpty().WithMessage("novelId không được trống");
            RuleFor(x => x.ChapterNumber > 0).NotEmpty().WithMessage("số chương không được trống");
            RuleFor(x => x.Title).NotEmpty().WithMessage("tiêu đề chương không được để trống")
                .MaximumLength(500).WithMessage("Tiêu đề không được phép quá 500 ký tự");
            RuleFor(x => x.price >= 0);
            RuleFor(x => x.Content).NotEmpty().WithMessage("nội dung chương không được để trống");
        }
    }
}
