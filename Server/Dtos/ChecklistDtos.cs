namespace Server.Dtos;

public record CreateChecklistRequest(string Name, CreateChecklistItemRequest[] Items);

public record UpdateChecklistRequest(
    string Name,
    bool IsCompleted,
    string[]? Comments,
    List<CreateChecklistItemRequest>? NewItems,
    List<UpdateChecklistItemRequest>? ExistingItems
);

public record CreateChecklistItemRequest(string Name, bool IsCompleted, string[]? Comments);

public record UpdateChecklistItemRequest(
    long Id,
    string Name,
    bool IsCompleted,
    string[]? Comments
);

public record ChecklistItemResponse(long Id, string Name, bool IsCompleted, string[]? Comments);

public record ChecklistResponse(
    long Id,
    string Name,
    bool IsCompleted,
    string[]? Comments,
    DateTime CreatedAt,
    DateTime EditedAt,
    List<ChecklistItemResponse>? Items
);
