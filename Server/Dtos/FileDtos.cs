namespace Server.Dtos;

public record CreateFileRequest(
    string Name,
    long? ParentId = null
);

public record UpdateFileRequest(
    long? Id,
    string Name,
    long? ParentId
);

public record FileResponse(
    long? Id,
    string? Name,
    DateTime CreatedAt,
    long? ParentId,
    string? ContentPath,
    string? ParentName = null
    );
