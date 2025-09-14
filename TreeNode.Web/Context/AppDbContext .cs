using Microsoft.EntityFrameworkCore;

namespace TreeNode.Web.Context;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Models.TreeNode> TreeNodes => Set<Models.TreeNode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Models.TreeNode>();
        e.ToTable("TreeNodes");
        e.HasKey(x => x.Id);

        e.Property(x => x.Title).HasMaxLength(200).IsRequired();

        e.HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict); // جلوگیری از cascade loop

    }
}
