using Comunitario.Application.Common.Abstractions;
using Comunitario.Domain.Common;
using Comunitario.Application.Common.ResultHandler;
using Comunitario.Application.Features.User.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Comunitario.Application.Features.User.Commands.Create;

public class CreateUserCommandHandler(IRepository repository) : ICommandHandler<CreateUserCommand, CreateUserResponseDto>
{
    public async Task<Result<CreateUserResponseDto>> Handle(CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var userExists = await repository.Users.FirstOrDefaultAsync(u => u.Username == command.Username && u.IsAvailable, cancellationToken);

        if (userExists is not null)
        {
            throw new UserExistsException("User already exists", userExists.Id);
        }

        var user = new Domain.Entities.User
        {
            FullName = command.FullName,
            Username = command.Username,
            Password = command.Password,
        };
        
        repository.Users.Add(user);
        await repository.SaveChangesAsync(cancellationToken);

        return await Task.FromResult(Result.Success(new CreateUserResponseDto(user.Username)));
    }
}