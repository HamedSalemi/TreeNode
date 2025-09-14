namespace TreeNode.Web.Dto;

public class TreeNodeView
{
    public long Id { get; set; }
    public string Title { get; set; } = null!;
    public long? ParentId { get; set; }
    public List<TreeNodeView> Children { get; set; } = new();
}