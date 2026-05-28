namespace Server.Dtos;

public record CreateChecklistInstanceRequest(long ChecklistId, long FolderId);

public record UpdateChecklistItemInstanceRequest(long Id, bool IsCompleted, string[]? Comments);

public record ChecklistItemInstanceResponse(
    long Id,
    string Name,
    bool IsCompleted,
    string[]? Comments
);

public record ChecklistInstanceResponse(
    long Id,
    string Name,
    bool IsCompleted,
    long FolderId,
    DateTime CreatedAt,
    DateTime EditedAt,
    List<ChecklistItemInstanceResponse>? ItemInstances
);
