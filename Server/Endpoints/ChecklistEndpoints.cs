using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Shared.Middleware;

namespace Server.Endpoints;

public static class ChecklistEndpoints
{
    public static void ConfigureChecklistEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/checklists");

        group.MapGet(
            "/",
            async (IChecklistService ChecklistService) =>
            {
                try
                {
                    var checklists = await ChecklistService.GetAllChecklistsAsync();
                    return Results.Ok(checklists);
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistmallar");
                }
            }
        )
        .WithSummary("Get all checklist templates")
        .WithDescription("Returns all available checklist templates with their items.")
        .WithGetResponses<List<ChecklistResponse>>()
        .WithTags("Checklist Templates");

        group.MapGet(
            "/{id:long}",
            async (IChecklistService ChecklistService, long id) =>
            {
                if (id <= 0)
                {
                    return Results.BadRequest("Ogiltigt ID.");
                }

                try
                {
                    var checklist = await ChecklistService.GetChecklistByIdAsync(id);
                    return checklist is not null ? Results.Ok(checklist) : Results.NotFound();
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistmallar");
                }
            }
        )
        .WithSummary("Get a checklist template")
        .WithDescription("Returns a specific checklist template with its items.")
        .WithGetResponses<ChecklistResponse>()
        .WithTags("Checklist Templates");

        group.MapDelete(
            "/{id:long}",
            async (IChecklistService ChecklistService, long id) =>
            {
                if (id <= 0)
                {
                    return Results.BadRequest("Ogiltigt ID.");
                }

                try
                {
                    var success = await ChecklistService.DeleteChecklistAsync(id);
                    if (!success)
                    {
                        return Results.NotFound();
                    }
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistmallar");
                }
            }
        )
        .WithSummary("Delete a checklist template")
        .WithDescription("Deletes a checklist template. Does not affect existing instances.")
        .WithDeleteResponses()
        .WithTags("Checklist Templates");

        group.MapPut(
            "/{id:long}",
            async (IChecklistService ChecklistService, long id, UpdateChecklistRequest request) =>
            {
                if (id <= 0)
                {
                    return Results.BadRequest("Ogiltigt ID.");
                }

                if (request == null || string.IsNullOrWhiteSpace(request.Name))
                {
                    return Results.BadRequest("Namn får inte vara tomt.");
                }

                try
                {
                    var result = await ChecklistService.UpdateChecklistAsync(id, request);
                    return result is not null ? Results.Ok(result) : Results.NotFound();
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistmallar");
                }
            }
        )
        .WithSummary("Update a checklist template")
        .WithDescription("Updates name and items for an existing checklist template.")
        .WithPutResponses<ChecklistResponse>()
        .WithTags("Checklist Templates");

        group.MapPost(
            "/",
            async (IChecklistService ChecklistService, CreateChecklistRequest request) =>
            {
                try
                {
                    if (request == null || string.IsNullOrWhiteSpace(request.Name))
                    {
                        return Results.BadRequest("Namn får inte vara tomt.");
                    }

                    var result = await ChecklistService.CreateChecklistAsync(request);

                    if (result == null)
                    {
                        return Results.Problem(
                            title: "Kunde inte skapa checklistan.",
                            detail: "Ett oväntat fel uppstod vid skapandet av checklistan.",
                            statusCode: StatusCodes.Status500InternalServerError
                        );
                    }

                    return Results.Created($"/api/checklists/{result.Id}", result);
                }
                catch (Exception ex)
                {
                    return ExceptionHandler.Handle(ex, "checklistmallar");
                }
            }
        )
        .WithSummary("Create a new checklist template")
        .WithDescription("Creates a new checklist template with the given name and items.")
        .WithCreatedResponse<ChecklistResponse>()
        .WithTags("Checklist Templates");
    }
}
