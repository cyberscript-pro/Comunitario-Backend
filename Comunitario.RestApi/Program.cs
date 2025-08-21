using Comunitario.Application;
using Comunitario.Infrastructure;
using Comunitario.Infrastructure.Common;
using Comunitario.RestApi.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddSignalR();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAll", policy =>
//     {
//         policy.AllowAnyHeader()
//             .AllowAnyMethod()
//             .AllowAnyOrigin()
//             .AllowCredentials();
//     });
// });

var app = builder.Build();
//app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Comunitario API Documentation")
            .WithTheme(ScalarTheme.Purple)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
            .WithModels(true)
            .WithSearchHotKey("k");
    });
}

app.UseHttpsRedirection();

app.MapHub<AlertHub>("/hubs/alerts");
app.MapUserEndpointPrueba();

app.Run();