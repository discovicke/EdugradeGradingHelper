namespace Server.Dtos;

public record CreateFileRequest(
    string Name,
    long? ParentId = null
);

public record UpdateFileRequest(
    string? Name,
    long? ParentId
);

public record FileResponse(
    long Id,
    string? Name,
    DateTime CreatedAt,
    string? Path,
    long? ParentId,
    string? ContentPath
);
