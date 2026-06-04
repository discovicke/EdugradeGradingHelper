namespace Server.Dtos;

/// <summary>
/// Begäran om att skapa en ny checklistmall.
/// </summary>
/// <param name="Name">Mallens namn.</param>
/// <param name="Items">Lista med items som mallen ska innehålla.</param>
public record CreateChecklistRequest(string Name, CreateChecklistItemRequest[] Items);

/// <summary>
/// Begäran om att uppdatera en befintlig checklistmall.
/// </summary>
/// <param name="Name">Mallens nya namn.</param>
/// <param name="NewItems">Nya items som ska läggas till (saknar Id).</param>
/// <param name="ExistingItems">Befintliga items som ska uppdateras (har Id).</param>
public record UpdateChecklistRequest(
    string Name,
    List<CreateChecklistItemRequest>? NewItems,
    List<UpdateChecklistItemRequest>? ExistingItems
);

/// <summary>
/// Begäran om att skapa ett nytt checklistitem (används vid skapande av mall).
/// </summary>
/// <param name="Name">Itemets namn/rad.</param>
public record CreateChecklistItemRequest(string Name);

/// <summary>
/// Begäran om att uppdatera ett befintligt checklistitem.
/// </summary>
/// <param name="Id">Itemets unika ID.</param>
/// <param name="Name">Itemets nya namn.</param>
public record UpdateChecklistItemRequest(long Id, string Name);

/// <summary>
/// Svar med metadata för ett checklistitem i en mall.
/// </summary>
public record ChecklistItemResponse(long Id, string Name);

/// <summary>
/// Svar med metadata för en checklistmall.
/// </summary>
public record ChecklistResponse(
    long Id,
    string Name,
    DateTime CreatedAt,
    DateTime EditedAt,
    List<ChecklistItemResponse>? Items
);
