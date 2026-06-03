namespace Server.Models;

public class Item
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContentPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool? IsCompleted { get; set; }
    public bool IsFile { get; set; }
    public long? ParentId { get; set; }
    public Item? Parent { get; set; }
    public List<Item> Children { get; set; } = [];
}
