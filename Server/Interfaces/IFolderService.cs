using Server.Dtos;

namespace Server.Interfaces;

public interface IFolderService
{
    Task<FolderResponse> CreateFolderAsync(CreateFolderRequest request);
    Task<FolderResponse?> GetFolderAsync(long id);
    Task<List<FolderResponse>> GetFolderChildrenAsync(long parentId);
    Task<List<FolderResponse>> GetSiblingFoldersAsync(long id);
    Task<List<FolderResponse>> GetRootFoldersAsync();
    Task<FolderTreeNodeResponse?> GetFolderTreeAsync(long id);
    Task<FolderArchiveResult> CreateRootArchiveAsync();
    Task<FolderArchiveResult> CreateFolderArchiveAsync(long id);
    Task<FolderResponse?> UpdateFolderAsync(long id, UpdateFolderRequest request);
    Task<bool> DeleteFolderAsync(long id);
    Task<List<FolderResponse>> GetSearchScopeFoldersAsync(long? folderId);
    Task RecalculateCompletionAsync(long folderId);
}
