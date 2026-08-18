using FluentValidation;
using NovelPlatform.Application.Features.Reviews.Commands;

namespace NovelPlatform.Application.Features.Reviews.Commands.CreateNovelReview
{
    public class CreateNovelReviewCommandValidator : AbstractValidator<CreateNovelReviewCommand>
    {
        public CreateNovelReviewCommandValidator()
        {
            RuleFor(x => x.Rating)
                .NotEmpty().WithMessage("Điểm đánh giá không được để trống")
                .InclusiveBetween(1, 5).WithMessage("Điểm đánh giá phải từ 1 đến 5");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("đánh giá không được để trống");
        }
    }
}

