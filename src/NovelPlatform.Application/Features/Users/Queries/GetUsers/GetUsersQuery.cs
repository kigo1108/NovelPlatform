using MediatR;
using NovelPlatform.Application.Features.Users.DTOs;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovelPlatform.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery(string? SearchKeyword = null, int Page = 1, int PageSize = 20) : IRequest<Result<ResultPaging<UserProfileDto>>>;

