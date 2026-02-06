using Microsoft.EntityFrameworkCore.Migrations;

namespace Simulator.DbLayer.Migrations
{
    public partial class AddStateToCondition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_Module_Name_AreaId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Simulator",
                table: "Condition",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId_State",
                schema: "Simulator",
                table: "Scenario",
                columns: new[] { "Name", "ModuleApiId", "AreaId", "State" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Module_Name_AreaId_State",
                schema: "Simulator",
                table: "Module",
                columns: new[] { "Name", "AreaId", "State" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId_State",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_Module_Name_AreaId_State",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId",
                schema: "Simulator",
                table: "Scenario",
                columns: new[] { "Name", "ModuleApiId", "AreaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Module_Name_AreaId",
                schema: "Simulator",
                table: "Module",
                columns: new[] { "Name", "AreaId" },
                unique: true);
        }
    }
}
