using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Server.Dtos;
using Server.Interfaces;

namespace Server.Endpoints;

public static class FileEndpoints
{
    public static void ConfigureFileEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/files");

        group.MapGet("/search-scope", async (IFileService FileService, [FromQuery] long? folderId) =>
        {
            try
            {
                var files = await FileService.GetSearchScopeFilesAsync(folderId);
                return Results.Ok(files);
            }
            catch (Exception)
            {
            return Results.StatusCode(StatusCodes.Status500InternalServerError);
            }
        });

        // TODO - POST: acceptera multipart/form-data med IFormFile, streama till disk, returnera id + createdAt
        // TODO - använd .DisableAntiforgery() om nödvändigt
        group.MapPost("/", async (IFileService FileService, [FromForm] string name, [FromForm] long? parentId, IFormFile fileData) =>
        {
            try
            {
                var request = new CreateFileRequest(name, parentId);
                var file = await FileService.CreateFileAsync(request, fileData);
                return Results.Created($"/api/files/{file.Id}", new { file.Id, file.CreatedAt });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: 400);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: 400);
            }
        }).DisableAntiforgery();

        // TODO - GET: hämta filmetadata → returnera 404 om inte fil eller folder finns
        group.MapGet("/{id:long}", async (IFileService FileService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }
            try
            {
                var file = await FileService.GetFileAsync(id);
                return file is not null ? Results.Ok(file) : Results.NotFound();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - lägg till separat GET /{id}/content som streamar filen från disk (Results.Stream/File)
        group.MapGet("/{id:long}/content", async (IFileService FileService, long id) =>
        {
            try
            {
                var file = await FileService.GetFileAsync(id);
                if (file is null)
                {
                    return Results.NotFound();
                }

                if (string.IsNullOrWhiteSpace(file.ContentPath))
                {
                    return Results.NotFound();
                }

                var fullPath = Path.IsPathRooted(file.ContentPath)
                    ? file.ContentPath
                    : Path.Combine(Directory.GetCurrentDirectory(), file.ContentPath);

                if (!File.Exists(fullPath)) return Results.NotFound();

                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fullPath, out var contentType))
                {
                    contentType = "application/octet-stream";
                }
                var stream = File.OpenRead(fullPath);
                return Results.Stream(stream, contentType);
            }
            catch
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - GET: hämta alla filer i en folder (utan innehåll) → returnera lista med id, namn, createdAt, path, parentId
        group.MapGet("/by-folder/{folderId:long}", async (IFileService FileService, long folderId) =>
        {
            if (folderId <= 0)
            {
                return Results.BadRequest("Ogiltigt mapp-ID.");
            }
            try
            {
                var files = await FileService.GetFolderFilesAsync(folderId);
                return files is not null ? Results.Ok(files) : Results.NotFound();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - GET: hämta alla filer (utan innehåll) → returnera lista med id, namn, createdAt, path, parentId
        group.MapGet("/", async (IFileService FileService) =>
        {
            try
            {
                var files = await FileService.GetAllFilesAsync();
                return Results.Ok(files);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: 404);
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - PUT: uppdatera fil (ENDAST NAMN på filen) → returnera 200 + uppdaterad fil eller 404
        group.MapPut("/{id:long}", async (IFileService FileService, long id, UpdateFileRequest request) =>
        {
            if (id <= 0) return Results.BadRequest("Ogiltig ID.");

            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Nytt filnamn måste anges.");
            }
            try
            {
                var file = await FileService.UpdateFileAsync(request);
                return file is not null ? Results.Ok(file) : Results.NotFound();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - DELETE: ta bort fil → returnera 204 eller 404
        group.MapDelete("/{id:long}", async (IFileService FileService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }
            try
            {
                var deleted = await FileService.DeleteFileAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });
    }
}
