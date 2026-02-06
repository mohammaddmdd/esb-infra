using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class ServiceOperatios : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OperationKind",
                table: "ModuleApiSteps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentStepId",
                table: "ModuleApiSteps",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MergeContent",
                table: "ModuleApiStepDecisions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MergeContent",
                table: "ModuleApiStepDataMapping",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OperationKind",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "ParentStepId",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "MergeContent",
                table: "ModuleApiStepDecisions");

            migrationBuilder.DropColumn(
                name: "MergeContent",
                table: "ModuleApiStepDataMapping");
        }
    }
}
