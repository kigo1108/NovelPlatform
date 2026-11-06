using MediatR;
using Microsoft.IdentityModel.Tokens;
using NovelPlatform.Application.Features.Genres.Queries.GetAllGenres;
using NovelPlatform.Application.Features.Users.DTOs;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Users.Queries.GetUsers;

public class GetUserQueryHandler : IRequestHandler<GetUsersQuery, Result<ResultPaging<UserProfileDto>>>
{
    private readonly IUserProfileRepo _userProfileRepo;
    public GetUserQueryHandler(IUserProfileRepo userProfileRepo)
    {
        _userProfileRepo = userProfileRepo;
    }
    public async Task<Result<ResultPaging<UserProfileDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _userProfileRepo.GetUsersPagingAsync(request.SearchKeyword, request.Page, request.PageSize);
        var dtoList = items.Select(n => UserProfileDto.MapToDto(n.User!)).ToList();
        var pagingResult = new ResultPaging<UserProfileDto>().SetResponsePaging(dtoList, totalCount, request.PageSize);
        return Result<ResultPaging<UserProfileDto>>.Ok(pagingResult);
    }
}
