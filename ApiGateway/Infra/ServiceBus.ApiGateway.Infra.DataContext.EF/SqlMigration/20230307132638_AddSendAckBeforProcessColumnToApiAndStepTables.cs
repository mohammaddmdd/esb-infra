using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddSendAckBeforProcessColumnToApiAndStepTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SendAckBeforeProcess",
                table: "ModuleApiSteps",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SendAckBeforeProcess",
                table: "ModuleApis",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SendAckBeforeProcess",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "SendAckBeforeProcess",
                table: "ModuleApis");
        }
    }
}
