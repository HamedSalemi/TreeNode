using Microsoft.EntityFrameworkCore;
using TreeNode.Web.Context;
using TreeNode.Web.Dto;
using TreeNode.Web.Models;

namespace TreeNode.Web.Service
{
    public class TreeService(AppDbContext context) : ITreeService
    {
        // 📌 گرفتن کل درخت یا زیرشاخه‌ها
        public async Task<List<TreeNodeView>> GetTreeAsync(long? parentId = null)
        {
            var nodes = await context.TreeNodes
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.Title)
                .ToListAsync();

            var result = new List<TreeNodeView>();

            foreach (var node in nodes)
            {
                result.Add(new TreeNodeView
                {
                    Id = node.Id,
                    Title = node.Title,
                    ParentId = node.ParentId,
                    Children = await GetTreeAsync(node.Id) // بازگشتی
                });
            }

            return result;
        }

        // 📌 گرفتن یک نود بر اساس Id
        public async Task<Models.TreeNode?> GetNodeByIdAsync(long id)
        {
            return await context.TreeNodes.FindAsync(id);
        }

        // 📌 ایجاد نود جدید
        public async Task CreateAsync(string title, long? parentId)
        {
            var node = new Models.TreeNode
            {
                Title = title,
                ParentId = parentId
            };
            context.TreeNodes.Add(node);
            await context.SaveChangesAsync();
        }

        // 📌 ویرایش نود
        public async Task UpdateAsync(long id, string title, long? parentId)
        {
            var node = await context.TreeNodes.FindAsync(id);
            if (node != null)
            {
                node.Title = title;
                node.ParentId = parentId;
                await context.SaveChangesAsync();
            }
        }

        // 📌 حذف نود به صورت بازگشتی
        public async Task DeleteAsync(long id)
        {
            var node = await context.TreeNodes
                .Include(x => x.Children)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (node != null)
            {
                DeleteRecursive(node);
                await context.SaveChangesAsync();
            }
        }

        private void DeleteRecursive(Models.TreeNode node)
        {
            // بارگذاری فرزندان برای حذف بازگشتی
            context.Entry(node).Collection(n => n.Children).Load();

            foreach (var child in node.Children.ToList())
            {
                DeleteRecursive(child);
            }

            context.TreeNodes.Remove(node);
        }
    }
}
