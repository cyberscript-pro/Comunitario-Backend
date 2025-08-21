using Comunitario.Application.Common.Abstractions;

namespace Comunitario.Application.Features.User.Commands.Create;

public class CreateUserCommand : ICommand<CreateUserResponseDto>
{
    public required string FullName { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
}