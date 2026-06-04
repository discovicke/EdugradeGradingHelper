using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Shared.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace Server.Endpoints;

public static class FolderEndpoints
{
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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Create a new folder")
        .WithDescription("Creates a new folder with the given name under an optional parent folder.")
        .WithCreatedResponse<FolderResponse>()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Get a folder")
        .WithDescription("Returns metadata for a specific folder with children (2 levels deep).")
        .WithGetResponses<FolderResponse>()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Get relevant files for a folder")
        .WithDescription("Returns files in the folder as well as all parent and child folders.")
        .WithGetResponses<List<FileResponse>>()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Get folder tree")
        .WithDescription("Returns the entire subtree as a hierarchical structure with name and type.")
        .WithGetResponses<FolderTreeNodeResponse>()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Download folder as ZIP")
        .WithDescription("Creates and downloads a ZIP archive with the folder's contents including checklists and logs.")
        .WithFolderArchiveResponses()
        .WithTags("Folders");

        group.MapGet("/root/archive", async (IFolderService FolderService) =>
        {
            try
            {
                var archive = await FolderService.CreateRootArchiveAsync();
                return Results.File(archive.Content, "application/zip", archive.FileName);
            }
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Download entire archive as ZIP")
        .WithDescription("Creates and downloads a ZIP archive with all folders and files.")
        .WithFolderArchiveResponses()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Get children of a folder")
        .WithDescription("Returns direct child folders (1 level deep) for a given folder.")
        .WithGetResponses<List<FolderResponse>>()
        .WithTags("Folders");

        group.MapGet("/search-scope", async (IFolderService FolderService, [FromQuery] long? folderId) =>
        {
            try
            {
                 var folders = await FolderService.GetSearchScopeFoldersAsync(folderId);
                return Results.Ok(folders);
            }
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Search within folder tree")
        .WithDescription("Returns all subfolders within a given folder (CTE-based traversal). Used for search.")
        .WithGetResponses<List<FolderResponse>>()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Get sibling folders")
        .WithDescription("Returns other folders with the same parent (siblings).")
        .WithGetResponses<List<FolderResponse>>()
        .WithTags("Folders");

        group.MapGet("/", async (IFolderService FolderService) =>
        {
            try
            {
                var folders = await FolderService.GetRootFoldersAsync();
                return Results.Ok(folders);
            }
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Get root folders")
        .WithDescription("Returns all folders at the root level (no parent).")
        .WithGetResponses<List<FolderResponse>>()
        .WithTags("Folders");

        group.MapPut("/{id:long}", async (IFolderService FolderService, long id, UpdateFolderRequest request) =>
        {
            if (id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }
            if (request == null)
            {
                return Results.BadRequest("Ogiltig begäran.");
            }
            try
            {
                var folder = await FolderService.UpdateFolderAsync(id, request);
                return folder is not null ? Results.Ok(folder) : Results.NotFound();
            }
            catch (Exception ex)
            {
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Update a folder")
        .WithDescription("""
            Changes the name and/or parent of a folder.
            - parentId: null  → move to root
            - parentId: 5     → move to folder 5
            - name: "new"     → rename (always send current parentId too)
            Validates against cycles and duplicate names.
            """)
        .WithPutResponses<FolderResponse>()
        .WithTags("Folders");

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
                return ExceptionHandler.Handle(ex, "mappar");
            }
        })
        .WithSummary("Delete a folder")
        .WithDescription("Deletes a folder and all its children (files and subfolders).")
        .WithDeleteResponses()
        .WithTags("Folders");
    }
}
