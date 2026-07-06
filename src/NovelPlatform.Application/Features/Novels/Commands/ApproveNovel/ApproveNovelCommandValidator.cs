using FluentValidation;

namespace NovelPlatform.Application.Features.Novels.Commands.ApproveNovel
{
    public class ApproveNovelCommandValidator : AbstractValidator<ApproveNovelCommand>
    {
        public ApproveNovelCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id tiểu thuyết không được để trống.");
        }
    }
}
