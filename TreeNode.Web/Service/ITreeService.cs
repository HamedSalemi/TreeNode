using TreeNode.Web.Dto;
using TreeNode.Web.Models;

namespace TreeNode.Web.Service
{
    public interface ITreeService
    {
        Task<List<TreeNodeView>> GetTreeAsync(long? parentId = null);
        Task<Models.TreeNode?> GetNodeByIdAsync(long id);
        Task CreateAsync(string title, long? parentId);
        Task UpdateAsync(long id, string title, long? parentId);
        Task DeleteAsync(long id);
    }
}