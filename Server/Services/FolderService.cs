using System.Data;
using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;
using System.Text.Json;
using ArchiveNode = Server.Helpers.FolderArchiveBuilderHelper.ArchiveNode;

namespace Server.Services;

public class FolderService(AppDbContext dbContext, CancellationManager cancellationManager)
    : IFolderService
{
    private const int FolderTreeDepth = 2;
    private const int ChildrenTreeDepth = 1;

    public Task<FolderResponse> CreateFolderAsync(CreateFolderRequest request)
    {
        return WithCancellationScopeAsync(
            $"create-folder:{request.ParentId}:{request.Name}",
            async token =>
            {
                try
                {
                    var folderExists = await dbContext.Items.AnyAsync(i =>
                        i.ParentId == request.ParentId
                        && i.Name.ToLower() == request.Name.ToLower()
                        && !i.IsFile,
                        token
                    );

                    if (folderExists)
                    {
                        throw new InvalidOperationException(
                            $"En mapp med namnet '{request.Name}' finns redan på denna plats."
                        );
                    }

                    var item = new Item
                    {
                        Name = request.Name,
                        IsFile = false,
                        ParentId = request.ParentId,
                        CreatedAt = DateTime.UtcNow,
                    };

                    dbContext.Items.Add(item);
                    await dbContext.SaveChangesAsync(token);

                    await dbContext.SaveChangesAsync(token);

                    var response = await GetFolderCoreAsync(item.Id, token);
                    return response!;
                }
                catch (InvalidOperationException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Ett oväntat fel uppstod när mappen skulle skapas.",
                        ex
                    );
                }
            }
        );
    }

    public Task<FolderResponse?> GetFolderAsync(long id)
    {
        return WithCancellationScopeAsync($"get-folder:{id}", token => GetFolderCoreAsync(id, token));
    }

    public Task<List<FolderResponse>> GetFolderChildrenAsync(long parentId)
    {
        return WithCancellationScopeAsync(
            $"get-folder-children:{parentId}",
            async token =>
            {
                var parentExists = await dbContext
                    .Items.AsNoTracking()
                    .AnyAsync(i => i.Id == parentId && !i.IsFile, token);

                if (!parentExists)
                    return [];

                var directChildren = await GetChildFolderProjectionsAsync(parentId, token);
                var result = new List<FolderResponse>(directChildren.Count);

                foreach (var child in directChildren)
                {
                    var mappedChild = await BuildFolderResponseAsync(
                        child,
                        ChildrenTreeDepth,
                        token
                    );
                    result.Add(mappedChild);
                }

                return result;
            }
        );
    }

    public Task<List<FolderResponse>> GetRootFoldersAsync()
    {
        return WithCancellationScopeAsync(
            "get-root-folders",
            async token =>
            {
                var roots = await dbContext
                    .Items.AsNoTracking()
                    .Where(i => i.ParentId == null && !i.IsFile)
                    .OrderBy(i => i.Name)
                    .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.ParentId))
                    .ToListAsync(token);

                var result = new List<FolderResponse>(roots.Count);

                foreach (var root in roots)
                {
                    var mappedRoot = await BuildFolderResponseAsync(root, ChildrenTreeDepth, token);
                    result.Add(mappedRoot);
                }

                return result;
            }
        );
    }

    public async Task<FolderTreeNodeResponse?> GetFolderTreeAsync(long id)
    {
        var rootNode = await BuildArchiveTreeAsync(id);
        return rootNode is null ? null : MapTreeNode(rootNode);
    }

    public async Task<FolderArchiveResult> CreateRootArchiveAsync()
    {
        var rootNode = await BuildArchiveTreeByParentIdAsync("root", null);
        return await CreateArchiveFromNodeAsync(rootNode);
    }

    public async Task<FolderArchiveResult> CreateFolderArchiveAsync(long id)
    {
        var rootNode = await BuildArchiveTreeAsync(id);
        if (rootNode is null)
            throw new KeyNotFoundException("Mappen hittades inte.");

        return await CreateArchiveFromNodeAsync(rootNode);
    }

    public Task<List<FolderResponse>> GetSiblingFoldersAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"get-siblings:{id}",
            async token =>
            {
                var currentFolder = await dbContext
                    .Items.AsNoTracking()
                    .Where(i => i.Id == id && !i.IsFile)
                    .Select(i => new { i.Id, i.ParentId })
                    .FirstOrDefaultAsync(token);

                if (currentFolder is null)
                    throw new KeyNotFoundException("Mappen hittades inte.");

                var siblingRows = await dbContext
                    .Items.AsNoTracking()
                    .Where(i => !i.IsFile && i.ParentId == currentFolder.ParentId && i.Id != id)
                    .OrderBy(i => i.Name)
                    .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.ParentId))
                    .ToListAsync(token);

                return siblingRows
                    .Select(sibling => new FolderResponse(
                        sibling.Id,
                        sibling.Name,
                        sibling.CreatedAt,
                        sibling.ParentId,
                        []
                    ))
                    .ToList();
            }
        );
    }

    public Task<FolderResponse?> UpdateFolderAsync(long id, UpdateFolderRequest request)
    {
        return WithCancellationScopeAsync(
            $"update-folder:{id}",
            async token =>
            {
                var item = await GetFolderEntityAsync(id, token);
                if (item is null)
                    return null;

                ApplyNameUpdate(item, request);
                await ApplyParentUpdateAsync(item, request);

                await dbContext.SaveChangesAsync(token);

                return await GetFolderCoreAsync(id, token);
            }
        );
    }

    public Task<bool> DeleteFolderAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"delete-folder:{id}",
            async token =>
            {
                try
                {
                    var deleted = await dbContext
                        .Items
                        .Where(i => i.Id == id && !i.IsFile)
                        .ExecuteDeleteAsync(token);

                    return deleted > 0;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        $"Ett fel uppstod vid radering av mapp {id}.",
                        ex
                    );
                }
            }
        );
    }

    public Task<List<FolderResponse>> GetSearchScopeFoldersAsync(long? folderId)
    {
        return WithCancellationScopeAsync(
            $"search-scope-folders:{folderId?.ToString() ?? "root"}",
            async token =>
            {
                if (folderId is null)
                {
                    return await dbContext
                        .Items.AsNoTracking()
                        .Where(i => !i.IsFile)
                        .OrderBy(i => i.Name)
                        .Select(i => new FolderResponse(
                            i.Id,
                            i.Name,
                            i.CreatedAt,
                            i.ParentId,
                            new List<FolderResponse>()
                        ))
                        .ToListAsync(token);
                }

                var descendantIds = await dbContext
                    .Database.SqlQuery<long>(
                        $"""
                        WITH RECURSIVE Descendants(Id, ParentId) AS (
                            SELECT Id, ParentId FROM Items WHERE Id = {folderId} AND IsFile = 0
                            UNION ALL
                            SELECT i.Id, i.ParentId FROM Items i
                            INNER JOIN Descendants d ON i.ParentId = d.Id
                            WHERE i.IsFile = 0
                        )
                        SELECT Id FROM Descendants WHERE Id != {folderId}
                        """
                    )
                    .ToListAsync(token);

                return await dbContext
                    .Items.AsNoTracking()
                    .Where(i => descendantIds.Contains(i.Id))
                    .OrderBy(i => i.Name)
                    .Select(i => new FolderResponse(
                        i.Id,
                        i.Name,
                        i.CreatedAt,
                        i.ParentId,
                        new List<FolderResponse>()
                    ))
                    .ToListAsync(token);
            }
        );
    }

    private async Task<FolderResponse?> GetFolderCoreAsync(long id, CancellationToken cancellationToken)
    {
        var root = await GetFolderProjectionByIdAsync(id, cancellationToken);
        if (root is null)
            return null;

        return await BuildFolderResponseAsync(root, FolderTreeDepth, cancellationToken);
    }

    private async Task<FolderResponse> BuildFolderResponseAsync(
        FolderProjection folder,
        int remainingDepth,
        CancellationToken cancellationToken
    )
    {
        List<FolderResponse> children = [];

        if (remainingDepth > 0)
        {
            var childProjections = await GetChildFolderProjectionsAsync(folder.Id, cancellationToken);
            children = new List<FolderResponse>(childProjections.Count);

            foreach (var child in childProjections)
            {
                var childResponse = await BuildFolderResponseAsync(
                    child,
                    remainingDepth - 1,
                    cancellationToken
                );
                children.Add(childResponse);
            }
        }

        return new FolderResponse(
            folder.Id,
            folder.Name,
            folder.CreatedAt,
            folder.ParentId,
            children
        );
    }

    private async Task<ArchiveNode?> BuildArchiveTreeAsync(long rootFolderId)
    {
        var rootFolder = await dbContext
            .Items.AsNoTracking()
            .Where(i => i.Id == rootFolderId && !i.IsFile)
            .Select(i => new ArchiveItemProjection(i.Id, i.Name, i.IsFile, i.ContentPath, i.CreatedAt))
            .FirstOrDefaultAsync();

        if (rootFolder is null)
            return null;

        return await BuildArchiveTreeRecursiveAsync(rootFolder);
    }

    private async Task<ArchiveNode> BuildArchiveTreeByParentIdAsync(string rootName, long? parentId)
    {
        var rootChildren = await dbContext
            .Items.AsNoTracking()
            .Where(i => i.ParentId == parentId)
            .OrderBy(i => i.IsFile)
            .ThenBy(i => i.Name)
            .Select(i => new ArchiveItemProjection(i.Id, i.Name, i.IsFile, i.ContentPath, i.CreatedAt))
            .ToListAsync();

        var mappedChildren = new List<ArchiveNode>(rootChildren.Count);
        foreach (var child in rootChildren)
        {
            var mappedChild = await BuildArchiveTreeRecursiveAsync(child);
            mappedChildren.Add(mappedChild);
        }

        return new ArchiveNode(rootName, false, null, DateTime.UtcNow, mappedChildren, []);
    }

    private async Task<FolderArchiveResult> CreateArchiveFromNodeAsync(ArchiveNode rootNode)
    {
        var safeRootName = FolderArchiveBuilderHelper.SanitizeEntrySegment(rootNode.Name);
        var archiveContent = await FolderArchiveBuilderHelper.CreateArchiveContentAsync(
            rootNode,
            safeRootName
        );

        return new FolderArchiveResult(
            $"{safeRootName}-{DateTime.UtcNow:yyyyMMddHHmmss}.zip",
            archiveContent
        );
    }

    private async Task<ArchiveNode> BuildArchiveTreeRecursiveAsync(ArchiveItemProjection node)
    {
        if (node.IsFile)
        {
            return new ArchiveNode(node.Name, true, node.ContentPath, node.CreatedAt, [], []);
        }

        var children = await dbContext
            .Items.AsNoTracking()
            .Where(i => i.ParentId == node.Id)
            .OrderBy(i => i.IsFile)
            .ThenBy(i => i.Name)
            .Select(i => new ArchiveItemProjection(i.Id, i.Name, i.IsFile, i.ContentPath, i.CreatedAt))
            .ToListAsync();

        var mappedChildren = new List<ArchiveNode>(children.Count);
        foreach (var child in children)
        {
            var mappedChild = await BuildArchiveTreeRecursiveAsync(child);
            mappedChildren.Add(mappedChild);
        }

        var checklistInstances = await GetChecklistArchiveProjectionsForFolderAsync(node.Id);
        var mappedChecklists = checklistInstances
            .Select(MapChecklistProjectionToPrint)
            .ToList();

        return new ArchiveNode(node.Name, false, null, node.CreatedAt, mappedChildren, mappedChecklists);
    }

    private static FolderTreeNodeResponse MapTreeNode(ArchiveNode node)
    {
        var children = node.Children.Select(MapTreeNode).ToList();

        return new FolderTreeNodeResponse(
            node.Name,
            node.IsFile ? "file" : "folder",
            children.Count > 0 ? children : null
        );
    }


    private Task<Item?> GetFolderEntityAsync(long id, CancellationToken cancellationToken)
    {
        return dbContext.Items.FirstOrDefaultAsync(i => i.Id == id && !i.IsFile, cancellationToken);
    }

    private static void ApplyNameUpdate(Item item, UpdateFolderRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Name))
            item.Name = request.Name;
    }

    private static Task ApplyParentUpdateAsync(Item item, UpdateFolderRequest request)
    {
        if (!request.ParentId.HasValue || request.ParentId.Value == item.ParentId)
            return Task.CompletedTask;

        item.ParentId = request.ParentId.Value;
        return Task.CompletedTask;
    }

    private Task<FolderProjection?> GetFolderProjectionByIdAsync(
        long id,
        CancellationToken cancellationToken
    )
    {
        return dbContext
            .Items.AsNoTracking()
            .Where(i => i.Id == id && !i.IsFile)
            .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.ParentId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<List<FolderProjection>> GetChildFolderProjectionsAsync(
        long parentId,
        CancellationToken cancellationToken
    )
    {
        return dbContext
            .Items.AsNoTracking()
            .Where(i => i.ParentId == parentId && !i.IsFile)
            .OrderBy(i => i.Name)
            .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.ParentId))
            .ToListAsync(cancellationToken);
    }

    private async Task<List<ChecklistArchiveProjection>> GetChecklistArchiveProjectionsForFolderAsync(
        long folderId
    )
    {
        var instances = await dbContext
            .ChecklistInstances.AsNoTracking()
            .Where(ci => ci.FolderId == folderId)
            .Include(ci => ci.ItemInstances)
            .OrderBy(ci => ci.Name)
            .ThenBy(ci => ci.CreatedAt)
            .ToListAsync();

        return instances
            .Select(ci => new ChecklistArchiveProjection(
                ci.Name,
                ci.IsCompleted,
                ci.Comments,
                ci.ItemInstances
                    .OrderBy(item => item.CreatedAt)
                    .Select(item => new ChecklistItemArchiveProjection(
                        item.Name,
                        item.IsCompleted,
                        item.Comments
                    ))
                    .ToList()
            ))
            .ToList();
    }

    private static ArchiveChecklistPrinterHelper.ChecklistPrint MapChecklistProjectionToPrint(
        ChecklistArchiveProjection checklist
    )
    {
        var checklistComments = NormalizeComments(checklist.Comments);

        var itemPrints = checklist.Items
            .Select(item => new ArchiveChecklistPrinterHelper.ChecklistItemPrint(
                item.Name,
                item.IsCompleted,
                NormalizeComments(item.Comments)
            ))
            .ToList();

        return new ArchiveChecklistPrinterHelper.ChecklistPrint(
            checklist.Name,
            checklist.IsCompleted,
            checklistComments,
            itemPrints
        );
    }

    private static List<string> NormalizeComments(IEnumerable<string>? comments)
    {
        var result = new List<string>();
        if (comments is null)
            return result;

        foreach (var rawComment in comments)
        {
            if (string.IsNullOrWhiteSpace(rawComment))
                continue;

            var trimmed = rawComment.Trim();

            // Legacy safeguard: Några rader kan innehålla en JSON-array payload som en ensam kommentar-sträng
            if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<string[]>(trimmed);
                    if (parsed is { Length: > 0 })
                    {
                        result.AddRange(parsed.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()));
                        continue;
                    }
                }
                catch
                {
                    // Behåll original om parsing av kommentar misslyckas
                }
            }

            result.Add(trimmed);
        }

        return result;
    }

    private async Task<T> WithCancellationScopeAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> operation
    )
    {
        var normalizedKey = $"{nameof(FolderService)}:{key}";
        var token = await cancellationManager.GetTokenAsync(normalizedKey);

        try
        {
            return await operation(token);
        }
        finally
        {
            await cancellationManager.CancelAsync(normalizedKey);
        }
    }

    private sealed record FolderProjection(long Id, string Name, DateTime CreatedAt, long? ParentId);
    private sealed record ArchiveItemProjection(
        long Id,
        string Name,
        bool IsFile,
        string? ContentPath,
        DateTime CreatedAt
    );

    private sealed record ChecklistArchiveProjection(
        string Name,
        bool IsCompleted,
        string[] Comments,
        List<ChecklistItemArchiveProjection> Items
    );

    private sealed record ChecklistItemArchiveProjection(
        string Name,
        bool IsCompleted,
        string[] Comments
    );


public async Task<List<FolderResponse>> GetSearchScopeFoldersAsync(long? folderId)
{
    if (folderId is null)
    {
        // Root: Hämta alla mappar
        return await dbContext.Items
            .AsNoTracking()
            .Where(i => !i.IsFile)
            .OrderBy(i => i.Name)
            .Select(i => new FolderResponse(i.Id, i.Name, i.CreatedAt, i.ParentId, new List<FolderResponse>()))
            .ToListAsync();
    }

    // CTE för att hämta alla mappar nedåt i trädet
    var descendantIds = await dbContext.Database.SqlQuery<long>($"""
        WITH RECURSIVE Descendants(Id, ParentId) AS (
            SELECT Id, ParentId FROM Items WHERE Id = {folderId} AND IsFile = 0
            UNION ALL
            SELECT i.Id, i.ParentId FROM Items i
            INNER JOIN Descendants d ON i.ParentId = d.Id
            WHERE i.IsFile = 0
        )
        SELECT Id FROM Descendants WHERE Id != {folderId}
        """)
        .ToListAsync();

    return await dbContext.Items
        .AsNoTracking()
        .Where(i => descendantIds.Contains(i.Id))
        .OrderBy(i => i.Name)
        .Select(i => new FolderResponse(i.Id, i.Name, i.CreatedAt, i.ParentId, new List<FolderResponse>()))
        .ToListAsync();
}


}
