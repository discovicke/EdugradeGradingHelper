namespace Server.Dtos;

public record CreateChecklistInstanceRequest(long ChecklistId, long FolderId);

public record UpdateChecklistInstanceRequest(
    string Name,
    bool IsCompleted,
    string[]? Comments,
    List<ChecklistItemInstanceResponse> Items
);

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
    string[]? Comments,
    long FolderId,
    DateTime CreatedAt,
    DateTime EditedAt,
    List<ChecklistItemInstanceResponse>? ItemInstances
);
