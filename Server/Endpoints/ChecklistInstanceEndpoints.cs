using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Shared.Middleware;

namespace Server.Endpoints;

public static class ChecklistInstanceEndpoints
{
    public static void ConfigureInstanceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/checklist-instances");

        group.MapPost(
            "/",
            async (IChecklistInstanceService service, CreateChecklistInstanceRequest request) =>
            {
                if (request is null)
                    return Results.BadRequest(new { error = "Request body får inte vara tom." });

                try
                {
                    var result = await service.CreateFromTemplateAsync(request);
                    return Results.Created($"/api/checklist-instances/{result!.Id}", result);
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistinstanser");
                }
            }
        )
        .WithSummary("Create checklist instance from template")
        .WithDescription("Creates a new checklist instance from an existing template and links it to a folder.")
        .WithCreatedResponse<ChecklistInstanceResponse>()
        .WithTags("Checklist Instances");

        group.MapGet(
            "/{id:long}",
            async (IChecklistInstanceService service, long id) =>
            {
                if (id <= 0)
                    return Results.BadRequest(new { error = "Ogiltigt ID." });

                try
                {
                    var result = await service.GetByIdAsync(id);
                    return result is not null
                        ? Results.Ok(result)
                        : Results.NotFound(new { error = "Checklist-instansen hittades inte." });
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistinstanser");
                }
            }
        )
        .WithSummary("Get a checklist instance")
        .WithDescription("Returns a specific checklist instance with all its items.")
        .WithGetResponses<ChecklistInstanceResponse>()
        .WithTags("Checklist Instances");

        group.MapGet(
            "/",
            async (IChecklistInstanceService service, long folderId) =>
            {
                if (folderId <= 0)
                    return Results.BadRequest(new { error = "Ogiltigt mapp-ID." });

                try
                {
                    var result = await service.GetByFolderAsync(folderId);
                    return Results.Ok(result);
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistinstanser");
                }
            }
        )
        .WithSummary("Get checklist instances for a folder")
        .WithDescription("Returns all checklist instances linked to a specific folder.")
        .WithGetResponses<List<ChecklistInstanceResponse>>()
        .WithTags("Checklist Instances");

        // GET /api/checklist-instances/relevant?folderId=1
        // Hittar alla relevanta mappar (föräldrar + undermappar), Hämtar checklistinstanser kopplade till dessa mappar.
        // Returnerar resultatet.

        group.MapGet(
            "/relevant",
            async (IChecklistInstanceService service, long folderId) =>
            {
                if (folderId <= 0)
                {
                    return Results.BadRequest(new { error = "Ogiltigt mapp-ID." });
                }

                try
                {
                    var result = await service.GetRelevantChecklistInstaceAsync(folderId);
                    return Results.Ok(result);
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistinstanser");
                }
            }
        );


        // PUT /api/checklist-instances/{id} – Uppdatera en instans
        group.MapPut(
            "/{id:long}",
            async (
                IChecklistInstanceService service,
                long id,
                UpdateChecklistInstanceRequest request
            ) =>
            {
                if (id <= 0)
                    return Results.BadRequest(new { error = "Ogiltigt ID." });
                if (request is null)
                    return Results.BadRequest(new { error = "Request body får inte vara tom." });

                try
                {
                    var result = await service.UpdateAsync(id, request);
                    return result is not null
                        ? Results.Ok(result)
                        : Results.NotFound(new { error = "Checklist-instansen hittades inte." });
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistinstanser");
                }
            }
        )
        .WithSummary("Update a checklist instance")
        .WithDescription("Updates items, comments and completion status for a checklist instance.")
        .WithPutResponses<ChecklistInstanceResponse>()
        .WithTags("Checklist Instances");

        group.MapDelete(
            "/{id:long}",
            async (IChecklistInstanceService service, long id) =>
            {
                if (id <= 0)
                    return Results.BadRequest(new { error = "Ogiltigt ID." });

                try
                {
                    var deleted = await service.DeleteAsync(id);
                    if (!deleted)
                        return Results.NotFound(
                            new { error = "Checklist-instansen hittades inte." }
                        );

                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistinstanser");
                }
            }
        )
        .WithSummary("Delete a checklist instance")
        .WithDescription("Deletes a checklist instance. It is not affected by the template.")
        .WithDeleteResponses()
        .WithTags("Checklist Instances");
    }
}
