using System.IO.Compression;

namespace Server.Helpers;

public static class FolderArchiveBuilderHelper
{
    public sealed record ArchiveNode(
        string Name,
        bool IsFile,
        string? ContentPath,
        DateTime CreatedAt,
        List<ArchiveNode> Children,
        List<ArchiveChecklistPrinterHelper.ChecklistPrint> Checklists
    );

    public static async Task<byte[]> CreateArchiveContentAsync(
        ArchiveNode rootNode,
        string rootEntryName,
        CancellationToken ct = default)
    {
        using var memoryStream = new MemoryStream();

        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            await AddNodeToArchiveAsync(archive, rootNode, rootEntryName, ct);
        }

        return memoryStream.ToArray();
    }

    public static string SanitizeEntrySegment(string segment)
    {
        if (string.IsNullOrWhiteSpace(segment))
            return "unnamed";

        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(segment.Select(c =>
            c == '/' || c == '\\' || invalidChars.Contains(c) ? '_' : c).ToArray());

        return string.IsNullOrWhiteSpace(sanitized) ? "unnamed" : sanitized;
    }

    private static async Task AddNodeToArchiveAsync(
        ZipArchive archive,
        ArchiveNode node,
        string currentPath,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (node.IsFile)
        {
            if (ArchiveLogPrinterHelper.IsLogFile(node.Name))
                return;

            if (string.IsNullOrWhiteSpace(node.ContentPath))
                throw new InvalidOperationException($"Filen '{node.Name}' saknar contentPath.");

            var sourcePath = ContentPathHelper.ResolveContentPath(node.ContentPath);
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException($"Filen '{node.Name}' hittades inte på disk.", sourcePath);

            var entry = archive.CreateEntry(currentPath, CompressionLevel.Optimal);
            await using var sourceStream = File.OpenRead(sourcePath);
            await using var entryStream = entry.Open();
            await sourceStream.CopyToAsync(entryStream, ct);
            return;
        }

        archive.CreateEntry($"{currentPath}/");

        var checklistFileNameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var checklist in node.Checklists)
        {
            var baseFileName = ArchiveChecklistPrinterHelper.BuildChecklistFileName(node.Name, checklist.Name);
            var safeBaseFileName = SanitizeEntrySegment(Path.GetFileNameWithoutExtension(baseFileName));
            var extension = ".txt";

            checklistFileNameCounts.TryGetValue(safeBaseFileName, out var currentCount);
            checklistFileNameCounts[safeBaseFileName] = currentCount + 1;

            var resolvedFileName = currentCount == 0
                ? $"{safeBaseFileName}{extension}"
                : $"{safeBaseFileName}-{currentCount + 1}{extension}";

            var checklistEntryPath = Path.Combine(currentPath, resolvedFileName).Replace('\\', '/');
            var checklistEntry = archive.CreateEntry(checklistEntryPath, CompressionLevel.Optimal);

            await using var checklistStream = checklistEntry.Open();
            await ArchiveChecklistPrinterHelper.WriteChecklistSummaryAsync(
                checklistStream,
                currentPath,
                checklist,
                DateTime.UtcNow,
                ct
            );
        }

        var folderLogFiles = node
            .Children.Where(child => child.IsFile && ArchiveLogPrinterHelper.IsLogFile(child.Name))
            .OrderBy(child => child.CreatedAt)
            .ToList();

        if (folderLogFiles.Count > 0)
        {
            var logSummaryEntryName = ArchiveLogPrinterHelper.BuildFolderLogSummaryFileName(currentPath);
            var logSummaryEntryPath = Path.Combine(currentPath, logSummaryEntryName).Replace('\\', '/');
            var logSummaryEntry = archive.CreateEntry(logSummaryEntryPath, CompressionLevel.Optimal);

            var logEntries = new List<ArchiveLogPrinterHelper.LogEntry>(folderLogFiles.Count);
            foreach (var logFile in folderLogFiles)
            {
                var message = await ArchiveLogPrinterHelper.ReadLogMessageFromFileAsync(
                    logFile.Name,
                    logFile.ContentPath,
                    ct
                );
                logEntries.Add(new ArchiveLogPrinterHelper.LogEntry(logFile.CreatedAt, message));
            }

            await using var logStream = logSummaryEntry.Open();
            await ArchiveLogPrinterHelper.WriteLogSummaryAsync(
                logStream,
                currentPath,
                logEntries,
                DateTime.UtcNow,
                ct
            );
        }

        foreach (var child in node.Children.Where(child => !(child.IsFile && ArchiveLogPrinterHelper.IsLogFile(child.Name))))
        {
            var childPath = Path.Combine(currentPath, SanitizeEntrySegment(child.Name)).Replace('\\', '/');
            await AddNodeToArchiveAsync(archive, child, childPath, ct);
        }
    }
}

