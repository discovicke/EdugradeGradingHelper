namespace Server.Helpers;

public static class ContentPathHelper
{
    public static string ResolveContentPath(string contentPath)
    {
        return Path.IsPathRooted(contentPath)
            ? contentPath
            : Path.Combine(Directory.GetCurrentDirectory(), contentPath);
    }
}

