using ApplicationException = Comunitario.Application.Common.Exceptions.ApplicationException;

namespace Comunitario.Application.Features.User.Exceptions;

public class UserExistsException(string message, Guid id) : ApplicationException(message)
{
    public override string ErrorCode { get; } = "User.Exists";

    public Guid UserId { get; } = id;
}