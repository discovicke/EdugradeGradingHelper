using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;

namespace Server.Shared.Middleware;

public static class ExceptionHandler
{
    public static IResult Handle(Exception ex, string domain)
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
            InvalidOperationException invalidOperationException => Results.Conflict(new ApiError(invalidOperationException.Message)),
            DbUpdateConcurrencyException => Results.NotFound(),
            DbUpdateException => Results.Problem(
                title: "Databasen är tillfälligt otillgänglig.",
                detail: $"Kunde inte slutföra {domain}-operationen. Försök igen om en stund.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            SqliteException => Results.Problem(
                title: "Databasen är tillfälligt otillgänglig.",
                detail: $"Kunde inte slutföra {domain}-operationen. Försök igen om en stund.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => Results.Problem(
                title: "Ett oväntat fel uppstod.",
                detail: $"Något gick fel vid hantering av {domain}.",
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
