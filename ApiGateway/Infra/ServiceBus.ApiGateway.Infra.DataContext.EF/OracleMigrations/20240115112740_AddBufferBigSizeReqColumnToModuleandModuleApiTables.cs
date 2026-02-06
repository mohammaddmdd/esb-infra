using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddBufferBigSizeReqColumnToModuleandModuleApiTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BUFFERBIGSIZEREQ",
                schema: "DBO",
                table: "MODULES",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BUFFERBIGSIZEREQ",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NUMBER(1)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BUFFERBIGSIZEREQ",
                schema: "DBO",
                table: "MODULES");

            migrationBuilder.DropColumn(
                name: "BUFFERBIGSIZEREQ",
                schema: "DBO",
                table: "MODULEAPIS");
        }
    }
}
