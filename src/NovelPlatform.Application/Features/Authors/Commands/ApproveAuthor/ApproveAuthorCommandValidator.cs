using FluentValidation;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor
{
    public class ApproveAuthorCommandValidator : AbstractValidator<ApproveAuthorCommand>
    {
        public ApproveAuthorCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id tác giả không được để trống.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái không hợp lệ.")
                .Must(s => s == AuthorStatus.Approved || s == AuthorStatus.Rejected)
                .WithMessage("Chỉ được phép chuyển sang trạng thái Approved hoặc Rejected.");
        }
    }
}
