namespace Server.Models;

public class ChecklistInstance
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public string[] Comments { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime EditedAt { get; set; } = DateTime.UtcNow;

    // FK → folder (Item när IsFile == false)
    public long FolderId { get; set; }
    public Item Folder { get; set; } = null!;

    public List<ChecklistItemInstance> ItemInstances { get; set; } = [];
}

public class ChecklistItemInstance
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public string[] Comments { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime EditedAt { get; set; } = DateTime.UtcNow;

    // FK → parent instance
    public long ChecklistInstanceId { get; set; }
    public ChecklistInstance ChecklistInstance { get; set; } = null!;
}
