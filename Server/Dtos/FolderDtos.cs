namespace Server.Dtos;

public record CreateFolderRequest(
    string Name,
    long? ParentId
);

public record UpdateFolderRequest(
    string? Name,
    long? ParentId
);

public record FolderResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    long? ParentId,
    List<FolderResponse>? Children
);
