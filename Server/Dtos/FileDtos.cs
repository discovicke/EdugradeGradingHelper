using Server.Models;

namespace Server.Dtos;

/// <summary>
/// Begäran om att skapa en ny fil. Kan inkludera <c>ConflictResolution</c> för att hantera
/// namnkonflikter om en fil med samma namn redan finns i målmappen.
/// </summary>
/// <param name="Name">Filens namn.</param>
/// <param name="ParentId">ID på mappen där filen ska sparas. Null för rot.</param>
/// <param name="ConflictResolution">Valfri konfliktlösningsstrategi (Overwrite, AutoRename, ManualRename). Null = ingen konflikthantering.</param>
public record CreateFileRequest(
    string Name,
    long? ParentId = null,
    ConflictEnum? ConflictResolution = null
);

/// <summary>
/// Begäran om att uppdatera en fil (namnbyte och/eller flytt). Kan inkludera <c>ConflictResolution</c>
/// för att hantera namnkonflikter om det nya namnet redan finns i målmappen.
/// </summary>
/// <param name="Id">ID på filen som ska uppdateras.</param>
/// <param name="Name">Nytt filnamn.</param>
/// <param name="ParentId">Ny mapp-ID (eller samma). Null = oförändrad.</param>
/// <param name="ConflictResolution">Valfri konfliktlösningsstrategi. Null = ingen konflikthantering.</param>
public record UpdateFileRequest(
    long? Id,
    string Name,
    long? ParentId,
    ConflictEnum? ConflictResolution = null
);

/// <summary>
/// Svar med filmetadata.
/// </summary>
/// <param name="Id">Filens ID.</param>
/// <param name="Name">Filens namn.</param>
/// <param name="CreatedAt">När filen skapades.</param>
/// <param name="ParentId">ID på mappen där filen ligger.</param>
/// <param name="ContentPath">Relativ sökväg till filen på disk.</param>
/// <param name="ParentName">Namnet på föräldramappen (ifylls vid behov).</param>
public record FileResponse(
    long? Id,
    string? Name,
    DateTime CreatedAt,
    long? ParentId,
    string? ContentPath,
    string? ParentName = null
    );