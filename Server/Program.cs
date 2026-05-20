using Scalar.AspNetCore;
using Server.Endpoints;
using Server.Services;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<FolderServices>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=Infrastructure/app.db"));


var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapFallbackToFile("index.html");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Minimal API Docs";
        options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.MapGet("/api/health", () =>
{
    return Results.Ok("I'm fine");
});

FolderEndpoints.ConfigureFolderEndpoints(app);

app.Run();
