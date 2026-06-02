using System.Text;

namespace Server.Helpers;

public static class ArchiveChecklistPrinterHelper
{
    public sealed record ChecklistItemPrint(
        string Name,
        bool IsCompleted,
        IReadOnlyList<string> Comments
    );

    public sealed record ChecklistPrint(
        string Name,
        bool IsCompleted,
        IReadOnlyList<string> Comments,
        IReadOnlyList<ChecklistItemPrint> Items
    );

    public static string BuildChecklistFileName(string folderName, string checklistName)
    {
        var safeFolder = string.IsNullOrWhiteSpace(folderName) ? "folder" : folderName.Trim();
        var safeChecklist = string.IsNullOrWhiteSpace(checklistName) ? "checklista" : checklistName.Trim();
        return $"{safeFolder}-{safeChecklist}.txt";
    }

    public static async Task WriteChecklistSummaryAsync(
        Stream stream,
        string folderPath,
        ChecklistPrint checklist,
        DateTime generatedAtUtc,
        CancellationToken ct = default)
    {
        await using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true);

        await writer.WriteLineAsync("Checklistexport");
        await writer.WriteLineAsync($"Mapp: {folderPath}");
        await writer.WriteLineAsync($"Checklista: {checklist.Name}");
        await writer.WriteLineAsync($"Status: {FormatStatus(checklist.IsCompleted)}");
        await writer.WriteLineAsync($"Genererad: {generatedAtUtc:yyyy-MM-dd HH:mm:ss} UTC");
        await writer.WriteLineAsync(new string('-', 64));

        if (checklist.Comments.Count > 0)
        {
            await writer.WriteLineAsync($"Kommentarer ({checklist.Name}):");
            foreach (var comment in checklist.Comments.Where(c => !string.IsNullOrWhiteSpace(c)))
            {
                ct.ThrowIfCancellationRequested();
                await writer.WriteLineAsync($"  {comment.Trim()}");
            }
            await writer.WriteLineAsync();
        }

        if (checklist.Items.Count == 0)
        {
            await writer.WriteLineAsync("Inga checklistpunkter.");
            await writer.FlushAsync(ct);
            return;
        }

        await writer.WriteLineAsync("Checklistpunkter:");
        for (var i = 0; i < checklist.Items.Count; i++)
        {
            var item = checklist.Items[i];
            ct.ThrowIfCancellationRequested();

            await writer.WriteLineAsync($"{i + 1}. [{FormatCheckbox(item.IsCompleted)}] {item.Name}");

            var itemComments = item.Comments.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();
            foreach (var comment in itemComments)
            {
                await writer.WriteLineAsync($"       - Kommentar: {comment.Trim()}");
            }
        }

        await writer.FlushAsync(ct);
    }

    private static string FormatStatus(bool isCompleted)
    {
        return isCompleted ? "Klar" : "Inte klar";
    }

    private static string FormatCheckbox(bool isCompleted)
    {
        return isCompleted ? "x" : " ";
    }
}

