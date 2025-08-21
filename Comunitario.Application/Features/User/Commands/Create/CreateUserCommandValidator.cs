using Comunitario.Application.Features.User.DTOs;
using Comunitario.Domain.Common;
using FluentValidation;

namespace Comunitario.Application.Features.User.Commands.Create;

public class CreateUserCommandValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserCommandValidator()
    {
        RuleFor(u => u.FullName)
            .NotEmpty().WithMessage("FullName is required")
            .MaximumLength(50).WithMessage("First name must not exceed 50 characters")
            .Matches("^[a-zA-Z ]*$").WithMessage("First name can only contain letters and spaces");
        
        RuleFor(u => u.Username)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters")
            .MaximumLength(50).WithMessage("Username must not exceed 50 characters")
            .Matches("^[a-zA-Z0-9_-]*$").WithMessage("Username can only contain letters, numbers, underscores and hyphens");
        
        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one number")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");
    }
}