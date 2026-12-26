using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Tenancy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveTenantPermissionScopeToTenantApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "permission_boundary_enabled",
                table: "tenant_apps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string[]>(
                name: "permission_keys",
                table: "tenant_apps",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.AddColumn<int>(
                name: "permission_version",
                table: "tenant_apps",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Carry the flat scope of each tenant onto every app grant of that tenant
            migrationBuilder.Sql(
                """
                UPDATE tenant_apps AS app
                SET permission_boundary_enabled = tenant.permission_boundary_enabled,
                    permission_keys = tenant.permission_keys,
                    permission_version = 1
                FROM tenants AS tenant
                WHERE tenant.id = app.tenant_id
                  AND (tenant.permission_boundary_enabled OR cardinality(tenant.permission_keys) > 0);
                """);

            migrationBuilder.DropColumn(
                name: "permission_boundary_enabled",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "permission_keys",
                table: "tenants");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "permission_boundary_enabled",
                table: "tenant_apps");

            migrationBuilder.DropColumn(
                name: "permission_keys",
                table: "tenant_apps");

            migrationBuilder.DropColumn(
                name: "permission_version",
                table: "tenant_apps");
        }
    }
}
