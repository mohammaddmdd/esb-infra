using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class HistoryColumnsAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Action",
                table: "Histories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntityId",
                table: "Histories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceId",
                table: "Histories",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
               name: "EntityType",
               table: "Histories",
               type: "nvarchar(500)",
               maxLength: 500,
               nullable: true,
               oldClrType: typeof(string),
               oldType: "nvarchar(max)",
               oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "Histories");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                table: "Histories");

            migrationBuilder.AlterColumn<int>(
                name: "Action",
                table: "Histories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
               name: "EntityType",
               table: "Histories",
               type: "nvarchar(max)",
               nullable: true,
               oldClrType: typeof(string),
               oldType: "nvarchar(500)",
               oldMaxLength: 500,
               oldNullable: true);
        }
    }
}
