using Server.Dtos;

namespace Server.Interfaces;

public interface IChecklistInstanceService
{
    Task<ChecklistInstanceResponse?> CreateFromTemplateAsync(
        CreateChecklistInstanceRequest request
    );
    Task<List<ChecklistInstanceResponse>> GetByFolderAsync(long folderId);
    Task<ChecklistInstanceResponse?> UpdateAsync(long id, UpdateChecklistInstanceRequest request);
    Task<bool> DeleteAsync(long id);
}
