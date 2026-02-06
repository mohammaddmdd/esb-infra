using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddNewFieldtoModuleApiStep : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "UseHttpRequestQueue",
                table: "ModuleApiSteps",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UseHttpRequestQueue",
                table: "ModuleApiSteps");          
        }
    }
}
