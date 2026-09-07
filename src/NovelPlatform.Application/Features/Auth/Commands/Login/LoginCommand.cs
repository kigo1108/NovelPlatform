using MediatR;
using NovelPlatform.Domain.Common;

using NovelPlatform.Application.DTOs.Auth;

namespace NovelPlatform.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Username, string Password) : IRequest<Result<AuthResponse>>;

