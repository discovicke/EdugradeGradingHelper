namespace Server.Models
{
    public class Item
    {
        public required int Id { get; set; }

        public required bool IsFile { get; set; }
        public required string Path { get; set; }
        public List<Item> SubItems = [];
    }
}
