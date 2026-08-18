using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Comments.Commands.CreateComment
{
    public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, Result<Guid>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly IChapterRepo _chapterRepo;
        // private readonly ICommentRepo _commentRepo; // Bạn sẽ cần tạo Repo này
        private readonly ICurrentUserContext _currentUserService;

        public CreateCommentCommandHandler(
            INovelRepo novelRepo, 
            IChapterRepo chapterRepo, 
            ICurrentUserContext currentUserService)
        {
            _novelRepo = novelRepo;
            _chapterRepo = chapterRepo;
            _currentUserService = currentUserService;
        }

        public async Task<Result<Guid>> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
        {
            // TODO: Viết logic xử lý:
            // 1. Kiểm tra Novel (và Chapter, Parent Comment nếu có) tồn tại.
            // 2. Tạo Comment mới.
            // 3. Lưu vào database và trả về Id.
            
            throw new NotImplementedException();
        }
    }
}

