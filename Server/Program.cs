using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Server.Endpoints;
using Server.Interfaces;
using Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IFolderService, FolderService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IChecklistService, ChecklistService>();
builder.Services.AddScoped<IChecklistInstanceService, ChecklistInstanceService>();
builder.Services.AddAntiforgery();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=Infrastructure/app.db")
);

var app = builder.Build();

// Skapa Uploads/_root om de inte finns vid start
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "Uploads", "_root"));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAntiforgery();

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

app.MapGet("/api/health", () => Results.Ok("I'm fine"));

app.ConfigureFolderEndpoints();
app.ConfigureFileEndpoints();
app.ConfigureChecklistEndpoints();
app.ConfigureInstanceEndpoints();
app.Run();
