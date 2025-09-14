using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TreeNode.Web.Migrations
{
    /// <inheritdoc />
    public partial class mig_final : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TreeNodes_ParentId_Order",
                table: "TreeNodes");

            migrationBuilder.DropIndex(
                name: "IX_TreeNodes_Path",
                table: "TreeNodes");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "TreeNodes");

            migrationBuilder.DropColumn(
                name: "Path",
                table: "TreeNodes");

            migrationBuilder.CreateIndex(
                name: "IX_TreeNodes_ParentId",
                table: "TreeNodes",
                column: "ParentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TreeNodes_ParentId",
                table: "TreeNodes");

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "TreeNodes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "TreeNodes",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TreeNodes_ParentId_Order",
                table: "TreeNodes",
                columns: new[] { "ParentId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_TreeNodes_Path",
                table: "TreeNodes",
                column: "Path");
        }
    }
}
