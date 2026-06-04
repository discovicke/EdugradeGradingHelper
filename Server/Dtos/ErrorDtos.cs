namespace Server.Dtos;

/// <summary>
/// Standardiserat fel-svar som returneras vid konflikter och valideringsfel.
/// </summary>
/// <param name="Error">En mänskligt läsbar beskrivning av felet.</param>
public record ApiError(string Error);
