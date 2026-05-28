// ChecklistInstanceEndpoints.cs — stubbed

using Server.Dtos;
using Server.Models;

namespace Server.Endpoints;

public static class ChecklistInstanceEndpoints
{
    public static void MapChecklistInstanceEndpoints(this WebApplication app)
    {
        // Skapa instans från mall
        app.MapPost(
            "/api/checklist-instance",
            async (CreateChecklistInstanceRequest request) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.CreateFromTemplateAsync
                return Results.Ok(
                    new ChecklistInstanceResponse(
                        Id: 1,
                        Name: "Brandcheck",
                        IsCompleted = false,
                        FolderId = request.FolderId,
                        CreatedAt = DateTime.UtcNow,
                        EditedAt = DateTime.UtcNow,
                        ItemInstances:
                        [
                            new ChecklistItemInstanceResponse(1, "Brandlarm testat", false, []),
                            new ChecklistItemInstanceResponse(2, "Räddningsväg klar", false, []),
                        ]
                    )
                );
            }
        );

        // Hämta alla instanser för en mapp
        app.MapGet(
            "/api/checklist-instance/{folderId}",
            async (long folderId) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.GetByFolderAsync
                return Results.Ok(
                    new List<ChecklistInstanceResponse>
                    {
                        new(
                            1,
                            "Brandcheck",
                            false,
                            folderId,
                            DateTime.UtcNow,
                            DateTime.UtcNow,
                            [
                                new(1, "Brandlarm testat", false, []),
                                new(2, "Räddningsväg klar", false, []),
                            ]
                        ),
                    }
                );
            }
        );

        // Uppdatera hela instans
        app.MapPut(
            "/api/checklist-instance/{id}",
            async (long id, UpdateChecklistInstanceRequest request) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.UpdateAsync
                return Results.Ok(
                    new ChecklistInstanceResponse(
                        Id: id,
                        Name: request.Name,
                        IsCompleted = request.IsCompleted,
                        FolderId: 1,
                        CreatedAt = DateTime.UtcNow,
                        EditedAt = DateTime.UtcNow,
                        ItemInstances: request.Items
                    )
                );
            }
        );

        // Ta bort instans
        app.MapDelete(
            "/api/checklist-instance/{id}",
            async (long id) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.DeleteAsync
                return Results.Ok();
            }
        );
    }
}
