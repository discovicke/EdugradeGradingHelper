using System.Text;

namespace Server.Helpers;

public static class ArchiveLogPrinterHelper
{
	public sealed record LogEntry(DateTime CreatedAt, string Message);

	public static bool IsLogFile(string fileName)
		=> fileName.EndsWith(".log", StringComparison.OrdinalIgnoreCase);

	public static string BuildFolderLogSummaryFileName(string currentPath)
	{
		var segments = currentPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
		if (segments.Length == 0)
			return "root-loggar.txt";

		var current = segments[^1];
		var parent = segments.Length > 1 ? segments[^2] : "root";
		return $"{parent}-{current}-loggar.txt";
	}

	public static async Task<string> ReadLogMessageFromFileAsync(
		string fileName,
		string? contentPath,
		CancellationToken ct = default)
	{
		var fallbackMessage = Path.GetFileNameWithoutExtension(fileName);

		if (string.IsNullOrWhiteSpace(contentPath))
			return RemoveTrailingLogSuffix(fallbackMessage);

		var sourcePath = ContentPathHelper.ResolveContentPath(contentPath);
		if (!File.Exists(sourcePath))
			return RemoveTrailingLogSuffix(fallbackMessage);

		var fileContent = await File.ReadAllTextAsync(sourcePath, ct);
		var normalizedContent = fileContent.ReplaceLineEndings(" ").Trim();

		return string.IsNullOrWhiteSpace(normalizedContent)
			? RemoveTrailingLogSuffix(fallbackMessage)
			: RemoveTrailingLogSuffix(normalizedContent);
	}

	public static async Task WriteLogSummaryAsync(
		Stream stream,
		string folderPath,
		IReadOnlyList<LogEntry> entries,
		DateTime generatedAtUtc,
		CancellationToken ct = default)
	{
		await using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true);

		await writer.WriteLineAsync("Loggexport");
		await writer.WriteLineAsync($"Mapp: {folderPath}");
		await writer.WriteLineAsync($"Genererad: {generatedAtUtc:yyyy-MM-dd HH:mm:ss} UTC");
		await writer.WriteLineAsync(new string('-', 64));

		foreach (var entry in entries)
		{
			ct.ThrowIfCancellationRequested();
			await writer.WriteLineAsync($"[{entry.CreatedAt:yyyy-MM-dd HH:mm:ss}] {entry.Message}");
		}

		await writer.FlushAsync(ct);
	}

	private static string RemoveTrailingLogSuffix(string text)
	{
		var trimmed = text.Trim();
		return trimmed.EndsWith(".log", StringComparison.OrdinalIgnoreCase)
			? trimmed[..^4].TrimEnd()
			: trimmed;
	}
}

