using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddHistoryAuditUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AUDITDETAIL",
                schema: "DBO",
                table: "HISTORIES",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AUDITDETAIL",
                schema: "DBO",
                table: "HISTORIES");
        }
    }
}
