using FluentValidation;
using NovelPlatform.Application.Features.Reviews.Commands;

namespace NovelPlatform.Application.Features.Reviews.Commands.UpdateNovelReview
{
    public class UpdateNovelReviewCommandValidator : AbstractValidator<UpdateNovelReviewCommand>
    {
        public UpdateNovelReviewCommandValidator()
        {
            RuleFor(x => x.Rating)
                .NotEmpty().WithMessage("Điểm đánh giá không được để trống")
                .InclusiveBetween(1, 5).WithMessage("Điểm đánh giá phải từ 1 đến 5");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("đánh giá không được để trống");
        }
    }
}

