using System.Data;
using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;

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
}
