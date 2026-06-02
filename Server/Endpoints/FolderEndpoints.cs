using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Server.Endpoints;

public static class FolderEndpoints
{
    private static IResult HandleFolderException(Exception ex)
    {
        return ex switch
        {
            NotImplementedException => Results.StatusCode(StatusCodes.Status501NotImplemented),
            ArgumentException argumentException => Results.BadRequest(argumentException.Message),
            KeyNotFoundException => Results.NotFound(),
            FileNotFoundException fileNotFoundException => Results.NotFound(new
            {
                error = fileNotFoundException.Message
            }),
            InvalidOperationException invalidOperationException => Results.Conflict(new
            {
                error = invalidOperationException.Message
            }),
            DbUpdateConcurrencyException => Results.NotFound(),
            DbUpdateException => Results.Problem(
                title: "Databasen är tillfälligt otillgänglig.",
                detail: "Kunde inte slutföra databasoperationen. Försök igen om en stund.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            SqliteException => Results.Problem(
                title: "Databasen är tillfälligt otillgänglig.",
                detail: "Kunde inte slutföra databasoperationen. Försök igen om en stund.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => Results.Problem(
                title: "Ett oväntat fel uppstod.",
                detail: "Något gick fel vid hantering av mappar.",
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }

    public static void ConfigureFolderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/folders");

        group.MapPost("/", async (IFolderService FolderService, CreateFolderRequest request) =>
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Mappnamn får inte vara tomt.");
            }

            try
            {
                var folder = await FolderService.CreateFolderAsync(request);

                return Results.Created($"/api/folders/{folder.Id}", folder);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/{id:long}", async (IFolderService FolderService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }

            try
            {
                var folder = await FolderService.GetFolderAsync(id);
                return folder is not null ? Results.Ok(folder) : Results.NotFound();
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/{id:long}/view", async (IFileService fileService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }

            try
            {
                var files = await fileService.GetRelevantFilesForFolderAsync(id);
                return Results.Ok(files);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/{id:long}/tree", async (IFolderService FolderService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }

            try
            {
                var tree = await FolderService.GetFolderTreeAsync(id);
                return tree is not null ? Results.Ok(tree) : Results.NotFound();
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/{id:long}/archive", async (IFolderService FolderService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }

            try
            {
                var archive = await FolderService.CreateFolderArchiveAsync(id);
                return Results.File(archive.Content, "application/zip", archive.FileName);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/root/archive", async (IFolderService FolderService) =>
        {
            try
            {
                var archive = await FolderService.CreateRootArchiveAsync();
                return Results.File(archive.Content, "application/zip", archive.FileName);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/{id:long}/children", async (IFolderService FolderService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }

            try
            {
                var folder = await FolderService.GetFolderAsync(id);
                if (folder is null)
                {
                    return Results.NotFound();
                }

                var children = await FolderService.GetFolderChildrenAsync(id);
                return Results.Ok(children);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/search-scope", async (IFolderService FolderService, [FromQuery] long? folderId) =>
        {
            try
            {
                 var folders = await FolderService.GetSearchScopeFoldersAsync(folderId);
                return Results.Ok(folders);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });


        group.MapGet("/{id:long}/siblings", async (IFolderService FolderService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }

            try
            {
                var siblings = await FolderService.GetSiblingFoldersAsync(id);
                return Results.Ok(siblings);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapGet("/", async (IFolderService FolderService) =>
        {
            try
            {
                var folders = await FolderService.GetRootFoldersAsync();
                return Results.Ok(folders);
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapPut("/{id:long}", async (IFolderService FolderService, long id, UpdateFolderRequest request) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Mappnamnet får inte vara tomt.");
            }
            try
            {
                var folder = await FolderService.UpdateFolderAsync(id, request);
                return folder is not null ? Results.Ok(folder) : Results.NotFound();
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });

        group.MapDelete("/{id:long}", async (IFolderService FolderService, long id) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }

            try
            {
                var deleted = await FolderService.DeleteFolderAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (Exception ex)
            {
                return HandleFolderException(ex);
            }
        });
    }
}
