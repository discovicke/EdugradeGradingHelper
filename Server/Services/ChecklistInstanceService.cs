using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

/// <summary>
/// Service för CRUD-operationer på checklist-instanser.
/// </summary>
public class ChecklistInstanceService(AppDbContext dbContext) : IChecklistInstanceService
{
    /// <summary>
    /// Skapar en ny checklist-instans från en checklist-mall.
    /// Kopierar mallens items som <see cref="ChecklistItemInstance"/>.
    /// </summary>
    /// <param name="request">Innehåller mall-ID och mapp-ID.</param>
    /// <returns>Den skapade instansen som <see cref="ChecklistInstanceResponse"/>.</returns>
    /// <exception cref="ArgumentException">Om mallen eller mappen inte hittas.</exception>
    public async Task<ChecklistInstanceResponse?> CreateFromTemplateAsync(
        CreateChecklistInstanceRequest request
    )
    {
        var template = await dbContext
            .Checklists.Include(templates => templates.Items)
            .FirstOrDefaultAsync(c => c.Id == request.ChecklistId);

        if (template is null)
            throw new ArgumentException("Checklist-mallen hittades inte.");

        if (!await dbContext.Items.AnyAsync(i => i.Id == request.FolderId))
            throw new ArgumentException("Mappen hittades inte.");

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

        // Spara den nya instansen i databasen
        dbContext.ChecklistInstances.Add(newInstance);
        await dbContext.SaveChangesAsync();

        return MapToResponse(newInstance);
    }

    /// <summary>
    /// Tar bort en checklist-instans med angivet ID.
    /// <see cref="ChecklistItemInstance"/> tas bort via cascade.
    /// </summary>
    /// <param name="id">Instansens unika ID.</param>
    /// <returns><c>true</c> om borttagningen lyckades, <c>false</c> om instansen inte hittades.</returns>
    public async Task<bool> DeleteAsync(long id)
    {
        var instance = await dbContext.ChecklistInstances.FindAsync(id);

        if (instance is null)
            return false;

        dbContext.ChecklistInstances.Remove(instance);
        await dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Hämtar en enskild checklist-instans med angivet ID.
    /// </summary>
    /// <param name="id">Instansens unika ID.</param>
    /// <returns><see cref="ChecklistInstanceResponse"/> om funnen, annars <c>null</c>.</returns>
    public async Task<ChecklistInstanceResponse?> GetByIdAsync(long id)
    {
        var instance = await dbContext
            .ChecklistInstances.Include(ci => ci.ItemInstances)
            .FirstOrDefaultAsync(ci => ci.Id == id);

        if (instance is null)
            return null;

        return MapToResponse(instance);
    }

    /// <summary>
    /// Hämtar alla checklist-instanser för en given mapp.
    /// </summary>
    /// <param name="folderId">Mappens unika ID.</param>
    /// <returns>En lista med <see cref="ChecklistInstanceResponse"/>.</returns>
    public async Task<List<ChecklistInstanceResponse>> GetByFolderAsync(long folderId)
    {
        var instances = await dbContext
            .ChecklistInstances.Include(ci => ci.ItemInstances)
            .Where(ci => ci.FolderId == folderId)
            .ToListAsync();

        return instances.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Uppdaterar en checklist-instans med angivet ID.
    /// Hanterar både nya items (<see cref="UpdateChecklistInstanceRequest.NewItems"/>) och
    /// uppdatering av befintliga items (<see cref="UpdateChecklistInstanceRequest.ExistingItems"/>).
    /// </summary>
    /// <param name="id">Instansens unika ID.</param>
    /// <param name="request">Data för uppdatering.</param>
    /// <returns>Den uppdaterade instansen som <see cref="ChecklistInstanceResponse"/>, eller <c>null</c> om instansen inte hittades.</returns>
    public async Task<ChecklistInstanceResponse?> UpdateAsync(
        long id,
        UpdateChecklistInstanceRequest request
    )
    {
        var instance = await dbContext
            .ChecklistInstances.Include(ci => ci.ItemInstances)
            .FirstOrDefaultAsync(ci => ci.Id == id);

        if (instance is null)
            return null;

        instance.Name = request.Name;
        instance.IsCompleted = request.IsCompleted;
        instance.Comments = request.Comments ?? [];
        instance.EditedAt = DateTime.UtcNow;

        // Hämta alla befintliga Idn från requesten
        var incomingIds = request.ExistingItems?.Select(i => i.Id).ToHashSet() ?? [];

        // Ta bort items som inte längre finns i requesten
        var toRemove = instance.ItemInstances.Where(i => !incomingIds.Contains(i.Id)).ToList();
        foreach (var remove in toRemove)
        {
            instance.ItemInstances.Remove(remove);
        }

        // Uppdatera befintliga items
        if (request.ExistingItems is not null)
        {
            foreach (var updatedItem in request.ExistingItems)
            {
                var existing = instance.ItemInstances.FirstOrDefault(i => i.Id == updatedItem.Id);
                if (existing is not null)
                {
                    existing.Name = updatedItem.Name;
                    existing.IsCompleted = updatedItem.IsCompleted;
                    existing.Comments = updatedItem.Comments ?? [];
                    existing.EditedAt = DateTime.UtcNow;
                }
            }
        }

        // Lägg till nya items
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

        await dbContext.SaveChangesAsync();

        return MapToResponse(instance);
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
                .ToList()
        );
    }
}
