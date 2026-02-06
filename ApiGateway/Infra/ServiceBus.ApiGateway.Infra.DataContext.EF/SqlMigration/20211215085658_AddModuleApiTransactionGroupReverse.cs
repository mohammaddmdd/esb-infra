using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddModuleApiTransactionGroupReverse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountTransactionGroup",
                table: "ModuleApis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "EnableTransactionGroup",
                table: "ModuleApis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EnableTransactionReverseGroup",
                table: "ModuleApis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReverseGroupConfig",
                table: "ModuleApis",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountTransactionGroup",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "EnableTransactionGroup",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "EnableTransactionReverseGroup",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "ReverseGroupConfig",
                table: "ModuleApis");
        }
    }
}
