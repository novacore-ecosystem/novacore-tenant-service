using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Tenancy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantConnectionNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "note",
                table: "tenant_connections",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "note",
                table: "tenant_connections");
        }
    }
}
