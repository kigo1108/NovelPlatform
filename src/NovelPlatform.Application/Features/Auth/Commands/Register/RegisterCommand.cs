using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Auth.Commands.Register;


public record RegisterCommand(string Username, string Email, string Password) : IRequest<Result<Guid>>;
