namespace Server.Models;

public class Item
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsFile { get; set; }
    public string Path { get; set; } = string.Empty;  // Automatiskt genererad vid databasförfrågan
    public long? ParentId { get; set; }
    public Item? Parent { get; set; }
    public List<Item> Children { get; set; } = [];
}
