using Server.Dtos;

namespace Server.Interfaces;

public interface IChecklistInstanceService
{
    Task<ChecklistInstanceResponse?> CreateFromTemplateAsync(
        CreateChecklistInstanceRequest request
    );
    Task<ChecklistInstanceResponse?> GetByIdAsync(long id);
    Task<List<ChecklistInstanceResponse>> GetByFolderAsync(long folderId);
    Task<List<ChecklistInstanceResponse>> GetRelevantChecklistInstaceAsync(long folderId);
    Task<ChecklistInstanceResponse?> UpdateAsync(long id, UpdateChecklistInstanceRequest request);
    Task<bool> DeleteAsync(long id);
}
