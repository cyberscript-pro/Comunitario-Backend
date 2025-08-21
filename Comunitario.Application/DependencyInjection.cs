using Comunitario.Application.Common.Abstractions;
using Comunitario.Application.Features.User.Commands.Create;
using Comunitario.Application.Features.User.DTOs;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Comunitario.Application;

public static class DependencyInjection
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssembliesOf(typeof(ICommandHandler<,>))
            .AddClasses(
                classes =>
                    classes.AssignableTo(typeof(IQueryHandler<,>)),
                publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(
                classes =>
                    classes.AssignableTo(typeof(ICommandHandler<,>)),
                publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(
                classes =>
                    classes.AssignableTo(typeof(ICommandHandler<>)),
                publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );

        services.AddScoped<IValidator<CreateUserDto>, CreateUserCommandValidator>();
    }
}