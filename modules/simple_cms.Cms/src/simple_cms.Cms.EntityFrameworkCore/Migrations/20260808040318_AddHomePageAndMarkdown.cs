using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace simple_cms.Cms.Migrations
{
    /// <inheritdoc />
    public partial class AddHomePageAndMarkdown : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHomePage",
                table: "CmsPages",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMarkdown",
                table: "CmsPages",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_CmsPages_TenantId_IsHomePage",
                table: "CmsPages",
                columns: new[] { "TenantId", "IsHomePage" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CmsPages_TenantId_IsHomePage",
                table: "CmsPages");

            migrationBuilder.DropColumn(
                name: "IsHomePage",
                table: "CmsPages");

            migrationBuilder.DropColumn(
                name: "IsMarkdown",
                table: "CmsPages");
        }
    }
}
