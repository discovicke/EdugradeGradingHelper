using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FolderServiceStub(AppDbContext dbContext) : IFolderService
{

    private const int FolderTreeDepth = 2;
    private const int ChildrenTreeDepth = 1;


    public Task<FolderResponse> CreateFolderAsync(CreateFolderRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<FolderResponse?> GetFolderAsync(long id)
    {
        var root = await GetFolderProjectionByIdAsync(id);
        if (root is null)
            return null;

        return await BuildFolderResponseAsync(root, FolderTreeDepth);
    }

    public async Task<List<FolderResponse>> GetFolderChildrenAsync(long parentId)
    {
        var parentExists = await dbContext.Items
            .AsNoTracking()
            .AnyAsync(i => i.Id == parentId && !i.IsFile);

        if (!parentExists)
            return [];

        var directChildren = await GetChildFolderProjectionsAsync(parentId);
        var result = new List<FolderResponse>(directChildren.Count);

        foreach (var child in directChildren)
        {
            var mappedChild = await BuildFolderResponseAsync(child, ChildrenTreeDepth);
            result.Add(mappedChild);
        }

        return result;
    }

    public async Task<List<FolderResponse>> GetRootFoldersAsync()
    {
        var roots = await dbContext.Items
            .AsNoTracking()
            .Where(i => i.ParentId == null && !i.IsFile)
            .OrderBy(i => i.Name)
            .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.Path, i.ParentId))
            .ToListAsync();

        // Root-listan bör vara lättviktig; barn hämtas via GetFolder/GetFolderChildren.
        return roots
            .Select(root => new FolderResponse(
                root.Id,
                root.Name,
                root.CreatedAt,
                root.Path,
                root.ParentId,
                []))
            .ToList();
    }

    public async Task<FolderResponse?> UpdateFolderAsync(long id, UpdateFolderRequest request)
    {
        // TODO: hämta item → uppdatera Name/ParentId → SaveChangesAsync → mappa svar
        try
        {
            var item = await dbContext.Items.FirstOrDefaultAsync(i => i.Id == id && !i.IsFile);
            if (item == null) return null;

            // Uppdatera namn
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                item.Name = request.Name;
            }

            // Uppdatera parentId och path om det ändras
            if (request.ParentId.HasValue && request.ParentId.Value != item.ParentId)
            {
                item.ParentId = request.ParentId.Value;
                // PathHelper för att räkna ut den nya path'en
                item.Path = await Server.Shared.PathHelper.BuildPathAsync(item.ParentId, item.Id, dbContext);
            }

            await dbContext.SaveChangesAsync();

            // Bygger svaret med TreeTraversalHelper 
            Func<long, CancellationToken, Task<IReadOnlyCollection<(long Id, string Name)>>> getChildren = async (parentId, ct) =>
            {
                var children = await dbContext.Items
                     .Where(i => i.ParentId == parentId && !i.IsFile)
                     .Select(i => new { i.Id, i.Name })
                     .ToListAsync(ct);
                return children.Select(c => (c.Id, c.Name)).ToList();
            };

            var tree = await Server.Helpers.TreeTraversalHelper.BuildTreeAsync(
                rootId: item.Id,
                 rootName: item.Name,
                 getChildrenAsync: getChildren,
                 maxDepth: 2
            );

            return Server.Helpers.TreeTraversalHelper.ProjectTree<long, FolderResponse>(tree, (node, children) =>
            {
                bool isRoot = node.Id == item.Id;
                return new FolderResponse(
                    Id: node.Id,
                    Name: node.Name,
                     CreatedAt: isRoot ? item.CreatedAt : default,
                     Path: isRoot ? item.Path : string.Empty, // Returnerar den nya pathen om den uppdaterades
                     ParentId: isRoot ? item.ParentId : default,
                     Children: children.ToList()
                );

            });
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ett fel uppstod vid uppdatering av mapp {id}.", ex);
        }
    }

    public async Task<bool> DeleteFolderAsync(long id)
    {
        try
        {
            var item = await dbContext.Items
                .Include(i => i.Children)
                .FirstOrDefaultAsync(i => i.Id == id && !i.IsFile);

            if (item == null) return false;

            if (item.Children != null && item.Children.Any())
            {
                throw new InvalidOperationException($"Mappen '{item.Name}' kan inte raderas eftersom den innehåller filer eller undermappar.");
            }

            dbContext.Items.Remove(item);
            await dbContext.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ett fel uppstod vid radering av mapp {id}.", ex);
        }

    }

    private async Task<FolderResponse> BuildFolderResponseAsync(FolderProjection folder, int remainingDepth)
    {
        List<FolderResponse> children = [];

        if (remainingDepth > 0)
        {
            var childProjections = await GetChildFolderProjectionsAsync(folder.Id);
            children = new List<FolderResponse>(childProjections.Count);

            foreach (var child in childProjections)
            {
                var childResponse = await BuildFolderResponseAsync(child, remainingDepth - 1);
                children.Add(childResponse);
            }
        }

        return new FolderResponse(
            folder.Id,
            folder.Name,
            folder.CreatedAt,
            folder.Path,
            folder.ParentId,
            children);
    }

    private Task<FolderProjection?> GetFolderProjectionByIdAsync(long id)
    {
        return dbContext.Items
            .AsNoTracking()
            .Where(i => i.Id == id && !i.IsFile)
            .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.Path, i.ParentId))
            .FirstOrDefaultAsync();
    }

    private Task<List<FolderProjection>> GetChildFolderProjectionsAsync(long parentId)
    {
        return dbContext.Items
            .AsNoTracking()
            .Where(i => i.ParentId == parentId && !i.IsFile)
            .OrderBy(i => i.Name)
            .Select(i => new FolderProjection(i.Id, i.Name, i.CreatedAt, i.Path, i.ParentId))
            .ToListAsync();
    }

    private sealed record FolderProjection(long Id, string Name, DateTime CreatedAt, string Path, long? ParentId);
}
