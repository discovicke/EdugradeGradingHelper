using Scalar.AspNetCore;
using Server.Endpoints;
using Server.Services;
using Server.Interfaces;
using Microsoft.EntityFrameworkCore;
using Backend.Infrastructure;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IFolderService, FolderServiceStub>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddAntiforgery();



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=Infrastructure/app.db"));


var app = builder.Build();


// skapa Uploads/ om den inte finns vid start
if (!Directory.Exists("Uploads"))
{
    Directory.CreateDirectory("Uploads");
}

using(var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),
    RequestPath = "/api/uploads"
});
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

app.MapGet("/api/health", () =>
{
    return Results.Ok("I'm fine");
});

FolderEndpoints.ConfigureFolderEndpoints(app);
FileEndpoints.ConfigureFileEndpoints(app);

app.Run();
