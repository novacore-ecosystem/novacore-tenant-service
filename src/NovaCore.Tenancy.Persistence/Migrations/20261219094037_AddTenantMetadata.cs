using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Tenancy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "metadata",
                table: "tenants",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "metadata",
                table: "tenants");
        }
    }
}
