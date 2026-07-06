using FluentValidation;

namespace NovelPlatform.Application.Features.Authors.Commands.DeleteAuthor
{
    public class DeleteAuthorCommandValidator : AbstractValidator<DeleteAuthorCommand>
    {
        public DeleteAuthorCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id tác giả không được để trống.");
        }
    }
}
