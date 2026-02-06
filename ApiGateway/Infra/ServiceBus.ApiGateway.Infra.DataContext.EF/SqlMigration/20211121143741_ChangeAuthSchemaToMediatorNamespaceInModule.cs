using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class ChangeAuthSchemaToMediatorNamespaceInModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AuthenticationSchema",
                table: "Modules",
                type: "varchar(500)",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte>(
                name: "AuthenticationSchema",
                table: "Modules",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)");
        }
    }
}
