using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    /// <inheritdoc />
    public partial class AddRequestAndResponseQueueToModuleApiStepAndCommunicationTypeToRequestEndPoint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommunicationType",
                table: "RequestEndPoints",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RequestQueue",
                table: "ModuleApiSteps",
                type: "nvarchar(800)",
                maxLength: 800,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponseQueue",
                table: "ModuleApiSteps",
                type: "nvarchar(800)",
                maxLength: 800,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommunicationType",
                table: "RequestEndPoints");

            migrationBuilder.DropColumn(
                name: "RequestQueue",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "ResponseQueue",
                table: "ModuleApiSteps");
        }
    }
}
