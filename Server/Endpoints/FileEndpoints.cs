using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;
using Server.Shared.Middleware;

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
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Search within file tree")
        .WithDescription("Returns all files within a folder tree (CTE-based traversal). Used for search.")
        .WithGetResponses<List<FileResponse>>()
        .WithTags("Files");

        group.MapPost("/", async (IFileService FileService, [FromForm] string name, [FromForm] long? parentId, [FromForm] ConflictEnum? conflictResolution, IFormFile fileData) =>
        {
            try
            {
                var request = new CreateFileRequest(name, parentId, conflictResolution);
                var file = await FileService.CreateFileAsync(request, fileData);
                return Results.Created($"/api/files/{file.Id}", new { file.Id, file.Name, file.CreatedAt });
            }
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        }).DisableAntiforgery()
        .Produces(StatusCodes.Status201Created)
        .Produces<string>(StatusCodes.Status400BadRequest)
        .Produces<ApiError>(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
        .WithSummary("Upload a file")
        .WithDescription("""
            Uploads a file. Accepts multipart/form-data with name, parentId and file data.
            Handles name conflicts via conflictResolution:
            - Overwrite: replaces existing file
            - AutoRename: creates unique name (e.g. "file (1).pdf")
            """)
        .WithTags("Files");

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
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Get file metadata")
        .WithDescription("Returns metadata for a specific file (name, path, date).")
        .WithGetResponses<FileResponse>()
        .WithTags("Files");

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
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Get file content")
        .WithDescription("Streams the file content from disk with the correct MIME type.")
        .WithGetResponses<FileResponse>()
        .WithTags("Files");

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
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Get files in a folder")
        .WithDescription("Returns all files that are directly in a specific folder.")
        .WithGetResponses<List<FileResponse>>()
        .WithTags("Files");

        group.MapGet("/", async (IFileService FileService) =>
        {
            try
            {
                var files = await FileService.GetAllFilesAsync();
                return Results.Ok(files);
            }
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Get all files")
        .WithDescription("Returns all files in the entire system.")
        .WithGetResponses<List<FileResponse>>()
        .WithTags("Files");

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
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Update a file")
        .WithDescription("""
            Updates name and/or content for a file.
            Accepts multipart/form-data (replace content) or JSON (metadata only).
            Handles name conflicts via conflictResolution.
            """)
        .WithPutResponses<FileResponse>()
        .WithTags("Files");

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
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "filer");
            }
        })
        .WithSummary("Delete a file")
        .WithDescription("Deletes a file from both the database and disk.")
        .WithDeleteResponses()
        .WithTags("Files");
    }
}
