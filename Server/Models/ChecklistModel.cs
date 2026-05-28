namespace Server.Models;

public class Checklist
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public string[] Comments { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime EditedAt { get; set; } = DateTime.UtcNow;
    public List<ChecklistItem> Items { get; set; } = [];
}

public class ChecklistItem
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public string[] Comments { get; set; } = [];
    public long ChecklistId { get; set; }
    public Checklist Checklist { get; set; } = null!;
}

