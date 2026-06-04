namespace Server.Dtos;

public record CreateChecklistInstanceRequest(long ChecklistId, long FolderId);

// Nya items som ska skapas (inget Id)
public record CreateChecklistItemInstanceRequest(string Name, bool IsCompleted, string[]? Comments);

// Befintliga items som ska uppdateras (har Id)
public record UpdateChecklistItemInstanceRequest(
    long Id,
    string Name,
    bool IsCompleted,
    string[]? Comments
);

public record UpdateChecklistInstanceRequest(
    string Name,
    bool IsCompleted,
    string[]? Comments,
    long FolderId,
    List<CreateChecklistItemInstanceRequest>? NewItems,
    List<UpdateChecklistItemInstanceRequest>? ExistingItems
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
    List<ChecklistItemInstanceResponse>? ItemInstances,
    string? FolderName = null
);
