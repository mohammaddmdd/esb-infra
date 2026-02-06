using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddIsActiveInApiStepTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
               name: "MediatorStepKind",
               table: "ModuleApiSteps",
               type: "int",
               nullable: false,
               defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StepRunningKind",
                table: "ModuleApiSteps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ModuleApiSteps",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "HttpRequestCallType",
                table: "RequestLogs",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MediatorStepKind",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "StepRunningKind",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "HttpRequestCallType",
                table: "RequestLogs");
        }
    }
}
