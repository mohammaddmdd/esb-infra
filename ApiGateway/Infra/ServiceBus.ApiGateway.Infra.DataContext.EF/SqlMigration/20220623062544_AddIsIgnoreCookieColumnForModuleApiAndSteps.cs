using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddIsIgnoreCookieColumnForModuleApiAndSteps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIgnoreCookie",
                table: "ModuleApiSteps",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsIgnoreCookie",
                table: "ModuleApis",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsIgnoreCookie",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "IsIgnoreCookie",
                table: "ModuleApis");
        }
    }
}
