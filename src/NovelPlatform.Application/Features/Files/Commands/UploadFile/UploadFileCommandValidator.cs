using FluentValidation;

namespace NovelPlatform.Application.Features.Files.Commands.UploadFile
{
    public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
    {
        public UploadFileCommandValidator()
        {
            RuleFor(x => x.FileName).NotEmpty().WithMessage("Tên file không được để trống");
            RuleFor(x => x.Length)
                .GreaterThan(0).WithMessage("File không được rỗng")
                .LessThanOrEqualTo(10 * 1024 * 1024).WithMessage("Kích thước file không vượt quá 10MB");
            RuleFor(x => x.ContentType).NotEmpty();
        }
    }
}
