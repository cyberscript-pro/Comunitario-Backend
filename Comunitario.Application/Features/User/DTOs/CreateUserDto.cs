using Comunitario.Application.Features.User.Commands.Create;

namespace Comunitario.Application.Features.User.DTOs;

public record CreateUserDto(
    string FullName,
    string Username,
    string Password
    );

public static class CreateUserDtoToCommand
{
    public static CreateUserCommand MapToCommand(this CreateUserDto dto)
    {
        return new CreateUserCommand
        {
            FullName = dto.FullName,
            Username = dto.Username,
            Password = dto.Password
        };
    }
}