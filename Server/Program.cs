using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapFallbackToFile("index.html");

app.MapGet("/api/health", () =>
{
    return Results.Ok("I'm fine");
}
);

app.Run();
