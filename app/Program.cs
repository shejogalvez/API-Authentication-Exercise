using app;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/secure-data", [Authorize] () =>
{
    return "this is very secure data";
})
.WithName("SecureData");

app.MapPost("/login", (string username, string password, [FromServices] IJwtTokenGenerator jwtTokenGenerator) =>
{
    var token = jwtTokenGenerator.GenerateToken(username, password);
    return Results.Ok(token) ?? Results.Unauthorized();
})
.WithName("Login");

app.Run();