namespace Server.Dtos;

/// <summary>
/// Begäran om att skapa en ny checklistinstans från en mall.
/// </summary>
/// <param name="ChecklistId">ID på checklistmallen att utgå från.</param>
/// <param name="FolderId">ID på mappen där instansen ska ligga.</param>
public record CreateChecklistInstanceRequest(long ChecklistId, long FolderId);

/// <summary>
/// Begäran om att skapa ett nytt item i en checklistinstans (inget Id — skapas av servern).
/// </summary>
public record CreateChecklistItemInstanceRequest(string Name, bool IsCompleted, string[]? Comments);

/// <summary>
/// Begäran om att uppdatera ett befintligt item i en checklistinstans (har Id).
/// </summary>
public record UpdateChecklistItemInstanceRequest(
    long Id,
    string Name,
    bool IsCompleted,
    string[]? Comments
);

/// <summary>
/// Begäran om att uppdatera en checklistinstans.
/// </summary>
public record UpdateChecklistInstanceRequest(
    string Name,
    bool IsCompleted,
    string[]? Comments,
    long FolderId,
    List<CreateChecklistItemInstanceRequest>? NewItems,
    List<UpdateChecklistItemInstanceRequest>? ExistingItems
);

/// <summary>
/// Svar med metadata för ett item i en checklistinstans.
/// </summary>
public record ChecklistItemInstanceResponse(
    long Id,
    string Name,
    bool IsCompleted,
    string[]? Comments
);

/// <summary>
/// Svar med metadata för en checklistinstans inklusive alla items och kommentarer.
/// </summary>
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
