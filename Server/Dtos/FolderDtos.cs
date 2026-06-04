namespace Server.Dtos;

/// <summary>
/// Begäran om att skapa en ny mapp.
/// </summary>
/// <param name="Name">Mappens namn.</param>
/// <param name="ParentId">ID på föräldermappen. Null för rotnivå.</param>
public record CreateFolderRequest(string Name, long? ParentId);

/// <summary>
/// Begäran om att uppdatera en mapp (namnbyte och/eller flytt).
/// parentId: null = flytta till root. Skicka alltid med nuvarande parentId vid rename.
/// </summary>
/// <param name="Name">Nytt namn. Null = oförändrat.</param>
/// <param name="ParentId">Ny förälder. Null = flytta till root. Samma värde som nuvarande = oförändrat.</param>
public record UpdateFolderRequest(string? Name, long? ParentId);

/// <summary>
/// Svar med mappmetadata.
/// </summary>
/// <param name="Id">Mappens unika ID.</param>
/// <param name="Name">Mappens namn.</param>
/// <param name="CreatedAt">När mappen skapades.</param>
/// <param name="ParentId">ID på föräldermappen. Null om rotnivå.</param>
/// <param name="Children">Lista över barnmappar (inkluderas baserat på djup).</param>
/// <param name="IsCompleted">Slutförandestatus baserat på checklistor och undermappar.</param>
public record FolderResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    long? ParentId,
    List<FolderResponse>? Children,
    bool? IsCompleted
);

/// <summary>
/// Trädnod för mappstruktur (namn + typ + barn).
/// </summary>
public record FolderTreeNodeResponse(
    string Name,
    string Type,
    List<FolderTreeNodeResponse>? Children
);

/// <summary>
/// Resultat av arkivskapande (ZIP-fil).
/// </summary>
public record FolderArchiveResult(string FileName, byte[] Content);
