using System.Security.Authentication;
using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

/// <summary>
/// Service för CRUD-operationer på checklist-instanser.
/// </summary>
public class ChecklistInstanceService(
    AppDbContext dbContext,
    CancellationManager cancellationManager,
    IFolderService folderService
) : IChecklistInstanceService
{
    /// <summary>
    /// Skapar en ny checklist-instans från en checklist-mall.
    /// Kopierar mallens items som <see cref="ChecklistItemInstance"/>.
    /// </summary>
    /// <param name="request">Innehåller mall-ID och mapp-ID.</param>
    /// <returns>Den skapade instansen som <see cref="ChecklistInstanceResponse"/>.</returns>
    /// <exception cref="ArgumentException">Om mallen eller mappen inte hittas.</exception>
    public Task<ChecklistInstanceResponse?> CreateFromTemplateAsync(
        CreateChecklistInstanceRequest request
    )
    {
        return WithCancellationScopeAsync<ChecklistInstanceResponse?>(
            $"create-instance:{request.ChecklistId}:{request.FolderId}",
            async token =>
            {
                var template = await dbContext
                    .Checklists.Include(templates => templates.Items)
                    .FirstOrDefaultAsync(c => c.Id == request.ChecklistId, token);

                if (template is null)
                    throw new ArgumentException("Checklist-mallen hittades inte.");

                if (!await dbContext.Items.AnyAsync(i => i.Id == request.FolderId, token))
                    throw new ArgumentException("Mappen hittades inte.");

                var exists = await dbContext.ChecklistInstances
                .AnyAsync(ci =>
                ci.FolderId == request.FolderId &&
                 ci.Name == template.Name,
                  token);
                if (exists)
                {
                    throw new InvalidOperationException("Denna checklist-instans finns redan i mappen.");
                }

                var newInstance = new ChecklistInstance
                {
                    Name = template.Name,
                    IsCompleted = false,
                    Comments = [],
                    FolderId = request.FolderId,
                    CreatedAt = DateTime.UtcNow,
                    EditedAt = DateTime.UtcNow,
                    ItemInstances = template
                        .Items.Select(item => new ChecklistItemInstance
                        {
                            Name = item.Name,
                            IsCompleted = false,
                            Comments = [],
                        })
                        .ToList(),
                };

                dbContext.ChecklistInstances.Add(newInstance);
                await dbContext.SaveChangesAsync(token);

                await folderService.RecalculateCompletionAsync(request.FolderId);

                return MapToResponse(newInstance);
            }
        );
    }

    /// <summary>
    /// Tar bort en checklist-instans med angivet ID.
    /// <see cref="ChecklistItemInstance"/> tas bort via cascade.
    /// </summary>
    /// <param name="id">Instansens unika ID.</param>
    /// <returns><c>true</c> om borttagningen lyckades, <c>false</c> om instansen inte hittades.</returns>
    public Task<bool> DeleteAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"delete-instance:{id}",
            async token =>
            {
                var instance = await dbContext.ChecklistInstances.FirstOrDefaultAsync(
                    ci => ci.Id == id,
                    token
                );

                if (instance is null)
                    return false;

                var folderId = instance.FolderId;

                dbContext.ChecklistInstances.Remove(instance);
                await dbContext.SaveChangesAsync(token);

                await folderService.RecalculateCompletionAsync(folderId);

                return true;
            }
        );
    }

    /// <summary>
    /// Hämtar en enskild checklist-instans med angivet ID.
    /// </summary>
    /// <param name="id">Instansens unika ID.</param>
    /// <returns><see cref="ChecklistInstanceResponse"/> om funnen, annars <c>null</c>.</returns>
    public Task<ChecklistInstanceResponse?> GetByIdAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"get-instance:{id}",
            async token =>
            {
                var instance = await dbContext
                    .ChecklistInstances.Include(ci => ci.ItemInstances)
                    .FirstOrDefaultAsync(ci => ci.Id == id, token);

                if (instance is null)
                    return null;

                return MapToResponse(instance);
            }
        );
    }

    /// <summary>
    /// Hämtar alla checklist-instanser för en given mapp.
    /// </summary>
    /// <param name="folderId">Mappens unika ID.</param>
    /// <returns>En lista med <see cref="ChecklistInstanceResponse"/>.</returns>
    public Task<List<ChecklistInstanceResponse>> GetByFolderAsync(long folderId)
    {
        return WithCancellationScopeAsync(
            $"get-instances-by-folder:{folderId}",
            async token =>
            {
                var instances = await dbContext
                    .ChecklistInstances.Include(ci => ci.ItemInstances)
                    .Where(ci => ci.FolderId == folderId)
                    .ToListAsync(token);

                return instances.Select(MapToResponse).ToList();
            }
        );
    }

    /// <summary>
    /// Uppdaterar en checklist-instans med angivet ID.
    /// Hanterar både nya items (<see cref="UpdateChecklistInstanceRequest.NewItems"/>) och
    /// uppdatering av befintliga items (<see cref="UpdateChecklistInstanceRequest.ExistingItems"/>).
    /// </summary>
    /// <param name="id">Instansens unika ID.</param>
    /// <param name="request">Data för uppdatering.</param>
    /// <returns>Den uppdaterade instansen som <see cref="ChecklistInstanceResponse"/>, eller <c>null</c> om instansen inte hittades.</returns>
    public Task<ChecklistInstanceResponse?> UpdateAsync(
        long id,
        UpdateChecklistInstanceRequest request
    )
    {
        return WithCancellationScopeAsync(
            $"update-instance:{id}",
            async token =>
            {
                var instance = await dbContext
                    .ChecklistInstances.Include(ci => ci.ItemInstances)
                    .FirstOrDefaultAsync(ci => ci.Id == id, token);

                if (instance is null)
                    return null;

                instance.Name = request.Name;
                instance.Comments = request.Comments ?? [];
                instance.EditedAt = DateTime.UtcNow;

                var incomingIds = request.ExistingItems?.Select(i => i.Id).ToHashSet() ?? [];

                var toRemove = instance
                    .ItemInstances.Where(i => !incomingIds.Contains(i.Id))
                    .ToList();
                foreach (var remove in toRemove)
                {
                    instance.ItemInstances.Remove(remove);
                }

                if (request.ExistingItems is not null)
                {
                    foreach (var updatedItem in request.ExistingItems)
                    {
                        var existing = instance.ItemInstances.FirstOrDefault(i =>
                            i.Id == updatedItem.Id
                        );
                        if (existing is not null)
                        {
                            existing.Name = updatedItem.Name;
                            existing.IsCompleted = updatedItem.IsCompleted;
                            existing.Comments = updatedItem.Comments ?? [];
                            existing.EditedAt = DateTime.UtcNow;
                        }
                    }
                }

                if (request.NewItems is not null)
                {
                    foreach (var newItem in request.NewItems)
                    {
                        instance.ItemInstances.Add(
                            new ChecklistItemInstance
                            {
                                Name = newItem.Name,
                                IsCompleted = newItem.IsCompleted,
                                Comments = newItem.Comments ?? [],
                            }
                        );
                    }
                }

                instance.IsCompleted =
                    instance.ItemInstances.Count > 0
                    && instance.ItemInstances.All(i => i.IsCompleted);

                await dbContext.SaveChangesAsync(token);

                await folderService.RecalculateCompletionAsync(instance.FolderId);

                return MapToResponse(instance);
            }
        );
    }

    public Task<List<ChecklistInstanceResponse>> GetRelevantChecklistInstaceAsync(long folderId)
    {
        return WithCancellationScopeAsync(
            $"get-relevant-instances-by-folder:{folderId}",
            async token =>
            {
                var relevantFolderIds = await GetRelevantFolderIdsAsync(folderId, token);

                var instances = await dbContext
                    .ChecklistInstances
                    .Include(ci => ci.ItemInstances)
                    .Include(ci => ci.Folder)
                    .Where(ci => relevantFolderIds
                    .Contains(ci.FolderId))
                    .ToListAsync(token);

                return instances
                .OrderBy(i => relevantFolderIds.IndexOf(i.FolderId))
                .Select(MapToResponse)
                .ToList();
            }
        );
    }

    /// <summary>
    /// Den här metoden hämtar alla relevanta mapp-ID:n kring en given mapp 
    /// både uppåt i hierarkin (föräldrar) och nedåt i hierarkin
    /// </summary>

    private async Task<List<long>> GetRelevantFolderIdsAsync(long folderId, CancellationToken token)
    {
        return await dbContext.Database.SqlQuery<long>(
    $"""
    WITH RECURSIVE
    Ancestors AS (
        SELECT Id, ParentId, 0 AS Depth
        FROM Items
        WHERE Id = {folderId} AND IsFile = 0

        UNION ALL

        SELECT i.Id, i.ParentId, a.Depth + 1
        FROM Items i
        INNER JOIN Ancestors a ON i.Id = a.ParentId
        WHERE i.IsFile = 0
    ),
    Descendants AS (
        SELECT Id, ParentId, 0 AS Depth
        FROM Items
        WHERE Id = {folderId} AND IsFile = 0

        UNION ALL

        SELECT i.Id, i.ParentId, d.Depth + 1
        FROM Items i
        INNER JOIN Descendants d ON i.ParentId = d.Id
        WHERE i.IsFile = 0
    )

    SELECT Id FROM (
        -- ROOT → CURRENT (ancestors reversed)
        SELECT Id, -Depth AS SortOrder
        FROM Ancestors

        UNION ALL

        -- DESCENDANTS
        SELECT Id, Depth AS SortOrder
        FROM Descendants
    ) x
    ORDER BY SortOrder
    """
    ).ToListAsync(token);
    }





    private async Task<T> WithCancellationScopeAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> operation
    )
    {
        var normalizedKey = $"{nameof(ChecklistInstanceService)}:{key}";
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

    /// <summary>
    /// Mappar en <see cref="ChecklistInstance"/>-entitet till en <see cref="ChecklistInstanceResponse"/>-DTO.
    /// </summary>
    private static ChecklistInstanceResponse MapToResponse(ChecklistInstance instance)
    {
        return new ChecklistInstanceResponse(
            Id: instance.Id,
            Name: instance.Name,
            IsCompleted: instance.IsCompleted,
            Comments: instance.Comments,
            FolderId: instance.FolderId,
            CreatedAt: instance.CreatedAt,
            EditedAt: instance.EditedAt,
            ItemInstances: instance
                .ItemInstances.Select(item => new ChecklistItemInstanceResponse(
                    Id: item.Id,
                    Name: item.Name,
                    IsCompleted: item.IsCompleted,
                    Comments: item.Comments
                ))
                .ToList(),
                FolderName: instance.Folder?.Name

        );
    }
}
