using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    public partial class AddNewFieldtoModuleApiStep : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "USEHTTPREQUESTQUEUE",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "USEHTTPREQUESTQUEUE",
                schema: "DBO",
                table: "MODULEAPISTEPS");
        }
    }
}
