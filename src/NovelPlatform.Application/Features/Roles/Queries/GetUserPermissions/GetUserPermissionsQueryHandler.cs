using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Queries.GetUserPermissions
{
    public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, Result<List<string>>>
    {
        private readonly IUserRepo _userRepo;

        public GetUserPermissionsQueryHandler(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<Result<List<string>>> Handle(GetUserPermissionsQuery request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result<List<string>>.Fail(new Error(ErrorCode.UserNotFound, "User không tồn tại."));

            var permissions = await _userRepo.GetPermissionsAsync(request.UserId, ct);
            return Result<List<string>>.Ok(permissions);
        }
    }
}
