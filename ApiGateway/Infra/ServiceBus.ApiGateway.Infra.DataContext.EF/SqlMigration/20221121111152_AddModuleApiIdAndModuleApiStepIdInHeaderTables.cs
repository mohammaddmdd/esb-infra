using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddModuleApiIdAndModuleApiStepIdInHeaderTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "Headers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Headers",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleApiId",
                table: "Headers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ModuleApiStepId",
                table: "Headers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiId",
                table: "Headers",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiStepId",
                table: "Headers",
                column: "ModuleApiStepId");

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_ModuleApis_ModuleApiId",
                table: "Headers",
                column: "ModuleApiId",
                principalTable: "ModuleApis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_ModuleApiSteps_ModuleApiStepId",
                table: "Headers",
                column: "ModuleApiStepId",
                principalTable: "ModuleApiSteps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_ModuleApis_ModuleApiId",
                table: "Headers");

            migrationBuilder.DropForeignKey(
                name: "FK_Headers_ModuleApiSteps_ModuleApiStepId",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_ModuleApiId",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_ModuleApiStepId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ModuleApiId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ModuleApiStepId",
                table: "Headers");

            migrationBuilder.AlterColumn<int>(
                name: "ModuleId",
                table: "Headers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
