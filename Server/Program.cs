using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/health", () =>
{
    return Results.Ok("I'm fine");
}
);

app.Run();
