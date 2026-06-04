using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Server.Services.OldFiles;

namespace Server.Endpoints;

public static class ChecklistInstanceEndpoints
{
    /// <summary>
    /// Hanterar undantag som uppstår i checklist-instans-endpoints och returnerar ett lämpligt HTTP-svar.
    /// </summary>
    private static IResult HandleChecklistInstanceException(Exception ex)
    {
        return ex switch
        {
            NotImplementedException => Results.StatusCode(StatusCodes.Status501NotImplemented),
            ArgumentException argumentException => Results.BadRequest(argumentException.Message),
            InvalidOperationException invalidOp => Results.Conflict(
                new { error = invalidOp.Message }
            ),
            DbUpdateConcurrencyException => Results.NotFound(),
            DbUpdateException => Results.Problem(
                title: "Databasen är tillfälligt otillgänglig.",
                detail: "Kunde inte slutföra databasoperationen. Försök igen om en stund.",
                statusCode: StatusCodes.Status503ServiceUnavailable
            ),
            SqliteException => Results.Problem(
                title: "Databasen är tillfälligt otillgänglig.",
                detail: "Kunde inte slutföra databasoperationen. Försök igen om en stund.",
                statusCode: StatusCodes.Status503ServiceUnavailable
            ),
            _ => Results.Problem(
                title: "Ett oväntat fel uppstod.",
                detail: "Något gick fel vid hantering av checklist-instanser.",
                statusCode: StatusCodes.Status500InternalServerError
            ),
        };
    }

    /// <summary>
    /// Konfigurerar alla endpoints för checklist-instanser under /api/checklist-instances.
    /// </summary>
    public static void ConfigureInstanceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/checklist-instances");

        // POST /api/checklist-instances – Skapa instans från mall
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
                    return HandleChecklistInstanceException(ex);
                }
            }
        );

        // GET /api/checklist-instances/{id} – Hämta en enskild instans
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
                    return HandleChecklistInstanceException(ex);
                }
            }
        );

        // GET /api/checklist-instances?folderId= – Hämta alla instanser för en mapp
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
                    return HandleChecklistInstanceException(ex);
                }
            }
        );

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
                    return HandleChecklistInstanceException(ex);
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
                    return HandleChecklistInstanceException(ex);
                }
            }
        );

        // DELETE /api/checklist-instances/{id} – Ta bort en instans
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
                    return HandleChecklistInstanceException(ex);
                }
            }
        );
    }
}
