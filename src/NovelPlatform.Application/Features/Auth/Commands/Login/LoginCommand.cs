using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Username, string Password) : IRequest<Result<string>>;

