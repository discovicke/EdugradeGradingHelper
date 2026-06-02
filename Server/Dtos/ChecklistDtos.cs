namespace Server.Dtos;

public record CreateChecklistRequest(string Name, CreateChecklistItemRequest[] Items);

public record UpdateChecklistRequest(
    string Name,
    List<CreateChecklistItemRequest>? NewItems,
    List<UpdateChecklistItemRequest>? ExistingItems
);

public record CreateChecklistItemRequest(string Name);

public record UpdateChecklistItemRequest(long Id, string Name);

public record ChecklistItemResponse(long Id, string Name);

public record ChecklistResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime EditedAt,
    List<ChecklistItemResponse>? Items
);
