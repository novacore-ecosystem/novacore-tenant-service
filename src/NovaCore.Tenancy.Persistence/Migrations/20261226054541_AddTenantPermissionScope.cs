using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Tenancy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantPermissionScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "permission_boundary_enabled",
                table: "tenants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string[]>(
                name: "permission_keys",
                table: "tenants",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "permission_boundary_enabled",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "permission_keys",
                table: "tenants");
        }
    }
}
