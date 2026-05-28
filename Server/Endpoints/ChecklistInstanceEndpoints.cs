// ChecklistInstanceEndpoints.cs — stubbed

using Server.Dtos;

namespace Server.Endpoints;

public static class ChecklistInstanceEndpoints
{
    public static void MapChecklistInstanceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/checklists/instances");

        // Skapa instans från mall
        group.MapPost(
            "/",
            async (CreateChecklistInstanceRequest request) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.CreateFromTemplateAsync
                return Results.Ok(
                    new ChecklistInstanceResponse(
                        Id: 1,
                        Name: "Brandcheck",
                        IsCompleted: false,
                        Comments: null,
                        FolderId: request.FolderId,
                        CreatedAt: DateTime.UtcNow,
                        EditedAt: DateTime.UtcNow,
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
        group.MapGet(
            "/{folderId:long}",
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
                            [
                                "Larmet fungerade inte vid första försöket, testade igen och det gick.",
                            ],
                            folderId,
                            DateTime.UtcNow,
                            DateTime.UtcNow,
                            [
                                new(
                                    1,
                                    "Brandlarm testat",
                                    true,
                                    ["Fungerade efter andra försöket"]
                                ),
                                new(2, "Räddningsväg klar", false, []),
                            ]
                        ),
                    }
                );
            }
        );

        // Uppdatera hela instans
        group.MapPut(
            "/{id:long}",
            async (long id, UpdateChecklistInstanceRequest request) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.UpdateAsync
                return Results.Ok(
                    new ChecklistInstanceResponse(
                        Id: id,
                        Name: request.Name,
                        IsCompleted: request.IsCompleted,
                        Comments: request.Comments,
                        FolderId: 1,
                        CreatedAt: DateTime.UtcNow.AddDays(-1), // Stub: i verkligheten behålls originalvärdet
                        EditedAt: DateTime.UtcNow,
                        ItemInstances: request.Items
                    )
                );
            }
        );

        // Ta bort instans
        group.MapDelete(
            "/{id:long}",
            async (long id) =>
            {
                // TODO: Ersätt med ChecklistInstanceService.DeleteAsync
                return Results.Ok();
            }
        );
    }
}
