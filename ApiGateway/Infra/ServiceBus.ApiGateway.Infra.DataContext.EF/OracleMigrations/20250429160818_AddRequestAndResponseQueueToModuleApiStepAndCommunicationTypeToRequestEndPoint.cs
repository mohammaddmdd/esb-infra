using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddRequestAndResponseQueueToModuleApiStepAndCommunicationTypeToRequestEndPoint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Communication_Type",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Request_Queue",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Response_Queue",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Communication_Type",
                schema: "DBO",
                table: "REQUESTENDPOINTS");

            migrationBuilder.DropColumn(
                name: "Request_Queue",
                schema: "DBO",
                table: "MODULEAPISTEPS");

            migrationBuilder.DropColumn(
                name: "Response_Queue",
                schema: "DBO",
                table: "MODULEAPISTEPS");
        }
    }
}
