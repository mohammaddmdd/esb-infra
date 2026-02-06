using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddModuleApiRequestLogInsertFilter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "InsertRequestBody",
                table: "ModuleApis",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "InsertResponseBody",
                table: "ModuleApis",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsertRequestBody",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "InsertResponseBody",
                table: "ModuleApis");
        }
    }
}
