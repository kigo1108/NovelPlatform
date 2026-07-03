using FluentValidation;

namespace NovelPlatform.Application.Features.Users.Commands.UpdateUserProfile
{
    public class UpdateUserProfileCommandValidator : AbstractValidator<UpdateUserProfileCommand>
    {
        public UpdateUserProfileCommandValidator()
        {
            // Gợi ý: RuleFor(x => x.UserId).NotEmpty();
            // Gợi ý: RuleFor(x => x.DisplayName).MaximumLength(100);
            // Gợi ý: Check MaximumLength cho AvatarUrl (500) và Bio (1000).
            RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId không được để trống.");
            RuleFor(x => x.DisplayName).MaximumLength(100).WithMessage("Tên hiển thị không được vượt quá 100 ký tự.");
            RuleFor(x => x.AvatarUrl).MaximumLength(500).WithMessage("URL ảnh đại diện không được vượt quá 500 ký tự.");
            RuleFor(x => x.Bio).MaximumLength(1000).WithMessage("Tiểu sử không được vượt quá 1000 ký tự.");
        }
    }
}
