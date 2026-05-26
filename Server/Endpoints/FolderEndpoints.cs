using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;
using Server.Dtos;
using Server.Interfaces;

namespace Server.Endpoints;

public static class FolderEndpoints
{
    public static void ConfigureFolderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/folders");

        // TODO - POST: skapa folder → returnera id + createdAt (ej hela foldern)
        group.MapPost("/", async (IFolderService FolderService, CreateFolderRequest request) =>
        {
            if(request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Mappnamn får inte vara tomt.");    
            }

            try
            {
                var folder = await FolderService.CreateFolderAsync(request);
                
                return Results.Created($"/api/folders/{folder.Id}", new {id = folder.Id, CreatedAt = folder.CreatedAt});
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - GET: hämta folder (inkl. children) → returnera 404 om inte folder finns
        group.MapGet("/{id:long}", async (IFolderService FolderService, long id) =>
        {
            if(id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID.");
            }

            try
            {
                var folder = await FolderService.GetFolderAsync(id);
                return folder is not null ? Results.Ok(folder) : Results.NotFound();
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - GET: Hämta alla children → returnera 404 om inte folder finns
        group.MapGet("/{id:long}/children", async (IFolderService FolderService, long id) =>
        {
            if(id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }

            try
            {
                var children = await FolderService.GetFolderChildrenAsync(id);
                return children is not null ? Results.Ok(children) : Results.NotFound();
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - GET: Hämta alla root-folders → returnera lista med id, namn, createdAt, path, parentId
        group.MapGet("/", async (IFolderService FolderService) =>
        {
            try
            {
                var folders = await FolderService.GetRootFoldersAsync();
                return Results.Ok(folders);
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });

        // TODO - PUT: uppdatera folder → returnera 200 + uppdaterad folder eller 404
        group.MapPut("/{id:long}", async (IFolderService FolderService, long id, UpdateFolderRequest request) =>
        {
             if(id <= 0)
             {
                 return Results.BadRequest("Ogiltigt ID");
             }
             if (request == null || string.IsNullOrWhiteSpace(request.Name))
             {
                 return Results.BadRequest("Mappnament får inte vara tomt.");
             }
             try
             {
                 var folder = await FolderService.UpdateFolderAsync(id, request);
                 return folder is not null ? Results.Ok(folder) : Results.NotFound();
             }
             catch (NotImplementedException)
             {
                 return Results.StatusCode(501);
             }
        });

        // TODO - DELETE: ta bort folder → returnera 204 eller 404
        group.MapDelete("/{id:long}", async (IFolderService FolderService, long id) =>
        {
            if(id <= 0)
            {
                return Results.BadRequest("Ogiltigt ID");
            }
            
            try
            {
                var deleted = await FolderService.DeleteFolderAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (NotImplementedException)
            {
                return Results.StatusCode(501);
            }
        });
    }
}
