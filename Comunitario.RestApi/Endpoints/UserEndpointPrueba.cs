using Comunitario.Application.Common.Abstractions;
using Comunitario.Application.Features.User.Commands.Create;
using Comunitario.Application.Features.User.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace Comunitario.RestApi.Endpoints;

public static class UserEndpointPrueba
{
    public static void MapUserEndpointPrueba(this WebApplication app)
    {
        var userGroup = app.MapGroup("/user")
            .WithOpenApi()
            .WithTags("User");
        
        userGroup.MapPost("/", async ([FromBody] CreateUserDto dto, [FromServices] IValidator<CreateUserDto> validator, [FromServices] ICommandHandler<CreateUserCommand, CreateUserResponseDto> handler ) =>
            {
                var validationResult = await validator.ValidateAsync(dto);

                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(x => new { x.PropertyName, x.ErrorMessage }).ToList();
                    return Results.BadRequest(errors);
                }

                var command = dto.MapToCommand();
                var result = await handler.Handle(command);
                
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
            })
        .WithOpenApi(operation => new OpenApiOperation()
        {
            Summary = "Creates a user",
            Description = "Creates a user in the system",
            Tags = new List<OpenApiTag> { new() { Name = "Users" } }
        });
    }
}