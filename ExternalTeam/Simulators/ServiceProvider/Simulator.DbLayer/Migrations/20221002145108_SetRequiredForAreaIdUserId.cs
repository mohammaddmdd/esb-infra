using Microsoft.EntityFrameworkCore.Migrations;

namespace Simulator.DbLayer.Migrations
{
    public partial class SetRequiredForAreaIdUserId : Migration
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

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Scenario",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Scenario",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Module",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Module",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Condition",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Condition",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_Module_Name_AreaId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Scenario",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Scenario",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Module",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Module",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Condition",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Condition",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId",
                schema: "Simulator",
                table: "Scenario",
                columns: new[] { "Name", "ModuleApiId", "AreaId" },
                unique: true,
                filter: "[AreaId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Module_Name_AreaId",
                schema: "Simulator",
                table: "Module",
                columns: new[] { "Name", "AreaId" },
                unique: true,
                filter: "[Name] IS NOT NULL AND [AreaId] IS NOT NULL");
        }
    }
}
