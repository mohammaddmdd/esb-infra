using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Simulator.DbLayer.Migrations
{
    public partial class EditMigrationDataWithDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenario_Name_ModuleApiId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_Module_Name",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Scenario",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Scenario",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Module",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Module",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                schema: "Simulator",
                table: "Condition",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "Condition",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Area",
                schema: "Simulator",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApiKey",
                schema: "Simulator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiKey", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApiKey_Area_AreaId",
                        column: x => x.AreaId,
                        principalSchema: "Simulator",
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "Simulator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Area_AreaId",
                        column: x => x.AreaId,
                        principalSchema: "Simulator",
                        principalTable: "Area",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_AreaId",
                schema: "Simulator",
                table: "Scenario",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId",
                schema: "Simulator",
                table: "Scenario",
                columns: new[] { "Name", "ModuleApiId", "AreaId" },
                unique: true,
                filter: "[AreaId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_UserId",
                schema: "Simulator",
                table: "Scenario",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApi_AreaId",
                schema: "Simulator",
                table: "ModuleApi",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApi_UserId",
                schema: "Simulator",
                table: "ModuleApi",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Module_AreaId",
                schema: "Simulator",
                table: "Module",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Module_Name_AreaId",
                schema: "Simulator",
                table: "Module",
                columns: new[] { "Name", "AreaId" },
                unique: true,
                filter: "[Name] IS NOT NULL AND [AreaId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Module_UserId",
                schema: "Simulator",
                table: "Module",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Condition_AreaId",
                schema: "Simulator",
                table: "Condition",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Condition_UserId",
                schema: "Simulator",
                table: "Condition",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiKey_AreaId",
                schema: "Simulator",
                table: "ApiKey",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiKey_Value",
                schema: "Simulator",
                table: "ApiKey",
                column: "Value",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Area_Name",
                schema: "Simulator",
                table: "Area",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_AreaId",
                schema: "Simulator",
                table: "User",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_User_UserName",
                schema: "Simulator",
                table: "User",
                column: "UserName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Condition_Area_AreaId",
                schema: "Simulator",
                table: "Condition",
                column: "AreaId",
                principalSchema: "Simulator",
                principalTable: "Area",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Condition_User_UserId",
                schema: "Simulator",
                table: "Condition",
                column: "UserId",
                principalSchema: "Simulator",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Module_Area_AreaId",
                schema: "Simulator",
                table: "Module",
                column: "AreaId",
                principalSchema: "Simulator",
                principalTable: "Area",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Module_User_UserId",
                schema: "Simulator",
                table: "Module",
                column: "UserId",
                principalSchema: "Simulator",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ModuleApi_Area_AreaId",
                schema: "Simulator",
                table: "ModuleApi",
                column: "AreaId",
                principalSchema: "Simulator",
                principalTable: "Area",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ModuleApi_User_UserId",
                schema: "Simulator",
                table: "ModuleApi",
                column: "UserId",
                principalSchema: "Simulator",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Scenario_Area_AreaId",
                schema: "Simulator",
                table: "Scenario",
                column: "AreaId",
                principalSchema: "Simulator",
                principalTable: "Area",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Scenario_User_UserId",
                schema: "Simulator",
                table: "Scenario",
                column: "UserId",
                principalSchema: "Simulator",
                principalTable: "User",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Condition_Area_AreaId",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.DropForeignKey(
                name: "FK_Condition_User_UserId",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.DropForeignKey(
                name: "FK_Module_Area_AreaId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropForeignKey(
                name: "FK_Module_User_UserId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropForeignKey(
                name: "FK_ModuleApi_Area_AreaId",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropForeignKey(
                name: "FK_ModuleApi_User_UserId",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropForeignKey(
                name: "FK_Scenario_Area_AreaId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropForeignKey(
                name: "FK_Scenario_User_UserId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropTable(
                name: "ApiKey",
                schema: "Simulator");

            migrationBuilder.DropTable(
                name: "User",
                schema: "Simulator");

            migrationBuilder.DropTable(
                name: "Area",
                schema: "Simulator");

            migrationBuilder.DropIndex(
                name: "IX_Scenario_AreaId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_Scenario_Name_ModuleApiId_AreaId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_Scenario_UserId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropIndex(
                name: "IX_ModuleApi_AreaId",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropIndex(
                name: "IX_ModuleApi_UserId",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropIndex(
                name: "IX_Module_AreaId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropIndex(
                name: "IX_Module_Name_AreaId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropIndex(
                name: "IX_Module_UserId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropIndex(
                name: "IX_Condition_AreaId",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.DropIndex(
                name: "IX_Condition_UserId",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.DropColumn(
                name: "AreaId",
                schema: "Simulator",
                table: "Scenario");

            migrationBuilder.DropColumn(
                name: "AreaId",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "AreaId",
                schema: "Simulator",
                table: "Module");

            migrationBuilder.DropColumn(
                name: "AreaId",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Simulator",
                table: "Scenario",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Simulator",
                table: "Module",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Simulator",
                table: "Condition",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Scenario_Name_ModuleApiId",
                schema: "Simulator",
                table: "Scenario",
                columns: new[] { "Name", "ModuleApiId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Module_Name",
                schema: "Simulator",
                table: "Module",
                column: "Name",
                unique: true);
        }
    }
}
