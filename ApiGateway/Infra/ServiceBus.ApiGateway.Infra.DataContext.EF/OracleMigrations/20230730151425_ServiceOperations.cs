using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    public partial class ServiceOperations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OPERATIONKIND",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PARENTSTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MERGECONTENT",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MERGECONTENT",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OPERATIONKIND",
                schema: "DBO",
                table: "MODULEAPISTEPS");

            migrationBuilder.DropColumn(
                name: "PARENTSTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPS");

            migrationBuilder.DropColumn(
                name: "MERGECONTENT",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS");

            migrationBuilder.DropColumn(
                name: "MERGECONTENT",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING");
        }
    }
}
