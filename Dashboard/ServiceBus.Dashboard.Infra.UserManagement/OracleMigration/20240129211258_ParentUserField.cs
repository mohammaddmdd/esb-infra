using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.Dashboard.Infra.UserManagement.OracleMigration
{
    /// <inheritdoc />
    public partial class ParentUserField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PARENTUSERID",
                schema: "DBO",
                table: "ASPNETUSERS",
                type: "NUMBER(10)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PARENTUSERID",
                schema: "DBO",
                table: "ASPNETUSERS");
        }
    }
}
