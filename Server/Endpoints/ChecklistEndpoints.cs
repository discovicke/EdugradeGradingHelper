using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;

namespace Server.Endpoints;

public static class ChecklistEndpoints
{
    /// <summary>
    /// Hanterar undantag som uppstår i checklist-endpoints och returnerar ett lämpligt HTTP-svar.
    /// </summary>
    /// <param name="ex">Undantaget som ska hanteras.</param>
    /// <returns>Ett HTTP-resultat baserat på undantagstypen.</returns>
    private static IResult HandleChecklistException(Exception ex)
    {
        return ex switch
        {
            NotImplementedException => Results.StatusCode(StatusCodes.Status501NotImplemented),
            InvalidOperationException invalidOp => Results.Conflict(invalidOp.Message),
            ArgumentException argumentException => Results.BadRequest(argumentException.Message),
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
                detail: "Något gick fel vid hantering av checklistor.",
                statusCode: StatusCodes.Status500InternalServerError
            ),
        };
    }

    /// <summary>
    /// Konfigurerar alla endpoints för checklistor under /api/checklists.
    /// </summary>
    /// <param name="app">WebApplication-instansen som endpoints registreras i.</param>
    public static void ConfigureChecklistEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/checklists");

        /// <summary>
        /// GET /api/checklists – Hämtar alla checklistor.
        /// </summary>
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
                    return HandleChecklistException(ex);
                }
            }
        );

        /// <summary>
        /// GET /api/checklists/{id} – Hämtar en enskild checklista med angivet ID.
        /// </summary>
        /// <param name="id">Checklistans unika ID.</param>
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
                    return HandleChecklistException(ex);
                }
            }
        );

        /// <summary>
        /// DELETE /api/checklists/{id} – Tar bort en checklista med angivet ID.
        /// </summary>
        /// <param name="id">Checklistans unika ID.</param>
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
                    return HandleChecklistException(ex);
                }
            }
        );

        /// <summary>
        /// PUT /api/checklists/{id} – Uppdaterar en befintlig checklista med angivet ID.
        /// </summary>
        /// <param name="id">Checklistans unika ID.</param>
        /// <param name="request">Uppdateringsdata med namn, status och eventuella checklisteobjekt.</param>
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
                    return HandleChecklistException(ex);
                }
            }
        );

        /// <summary>
        /// POST /api/checklists – Skapar en ny checklista med angivet namn.
        /// </summary>
        /// <param name="request">Data för den nya checklistan (namn).</param>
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
                    return HandleChecklistException(ex);
                }
            }
        );
    }
}
