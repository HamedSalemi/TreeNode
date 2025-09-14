namespace TreeNode.Web.Models
{
    public class TreeNode
    {
        public long Id { get; set; }
        public string Title { get; set; } = null!;

        public long? ParentId { get; set; }
        public TreeNode? Parent { get; set; }

        public ICollection<TreeNode> Children { get; set; } = new List<TreeNode>();

    }
}
