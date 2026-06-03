using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Endpoints;

public static class FileEndpoints
{
    /// <summary>
    /// Konfigurerar alla fil-relaterade API-endpoints under /api/files.
    /// </summary>
    public static void ConfigureFileEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/files");

        /// <summary>
        /// GET /api/files/search-scope?folderId= – Hämtar filer inom en sök-scopemapp (CTE-baserat).
        /// </summary>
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

        /// <summary>
        /// POST /api/files – Skapar en ny fil. Accepterar multipart/form-data med namn, parentId,
        /// fildata och valfri conflictResolution (Overwrite, AutoRename, ManualRename).
        /// Returnerar 201 Created vid lyckad skapelse, 409 Conflict vid konflikt.
        /// </summary>
        group.MapPost("/", async (IFileService FileService, [FromForm] string name, [FromForm] long? parentId, [FromForm] ConflictEnum? conflictResolution, IFormFile fileData) =>
        {
            try
            {
                var request = new CreateFileRequest(name, parentId, conflictResolution);
                var file = await FileService.CreateFileAsync(request, fileData);
                return Results.Created($"/api/files/{file.Id}", new { file.Id, file.Name, file.CreatedAt });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: 400);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: 400);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        }).DisableAntiforgery();

        /// <summary>
        /// GET /api/files/{id} – Hämtar filmetadata för en specifik fil.
        /// </summary>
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

        /// <summary>
        /// GET /api/files/{id}/content – Streamar filens innehåll från disk.
        /// </summary>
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

        /// <summary>
        /// GET /api/files/by-folder/{folderId} – Hämtar alla filer i en specifik mapp.
        /// </summary>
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

        /// <summary>
        /// GET /api/files – Hämtar alla filer i systemet.
        /// </summary>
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

        /// <summary>
        /// PUT /api/files/{id} – Uppdaterar en fil. Accepterar både JSON (metadata-ändring)
        /// och multipart/form-data (ersätta innehåll med filuppladdning).
        /// Kan inkludera ConflictResolution i JSON för att hantera namnkonflikter.
        /// Returnerar 409 Conflict vid konflikt.
        /// </summary>
        group.MapPut("/{id:long}", async (IFileService FileService, long id, HttpContext httpContext) =>
        {
            try
            {
                if (httpContext.Request.HasFormContentType)
                {
                    var form = await httpContext.Request.ReadFormAsync();
                    var name = form["name"].FirstOrDefault();
                    var parentIdStr = form["parentId"].FirstOrDefault();
                    var fileData = form.Files.GetFile("fileData");

                    if (string.IsNullOrWhiteSpace(name))
                        return Results.BadRequest("Nytt filnamn måste anges.");

                    if (fileData is null)
                        return Results.BadRequest("Fildata saknas.");

                    long? parentId = long.TryParse(parentIdStr, out var pid) && pid > 0 ? pid : null;

                    var request = new UpdateFileRequest(id, name, parentId);
                    var file = await FileService.UpdateFileWithContentAsync(request, fileData);
                    return file is not null ? Results.Ok(file) : Results.NotFound();
                }

                var updateRequest = await httpContext.Request.ReadFromJsonAsync<UpdateFileRequest>();
                if (updateRequest == null || string.IsNullOrWhiteSpace(updateRequest.Name))
                    return Results.BadRequest("Nytt filnamn måste anges.");

                var result = await FileService.UpdateFileAsync(updateRequest);
                return result is not null ? Results.Ok(result) : Results.NotFound();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: 400);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        /// <summary>
        /// DELETE /api/files/{id} – Raderar en fil (metadata + diskfil).
        /// </summary>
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