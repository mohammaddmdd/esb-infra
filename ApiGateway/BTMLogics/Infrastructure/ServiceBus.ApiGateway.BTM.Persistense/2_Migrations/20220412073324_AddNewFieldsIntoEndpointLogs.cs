using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddNewFieldsIntoEndpointLogs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "ResponseDateTime",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "datetime",
                nullable: true,
                defaultValueSql: "getdate()",
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldDefaultValueSql: "getdate()");

            migrationBuilder.AddColumn<Guid>(
                name: "EndPointId",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "uniqueidentifier",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointUrl",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InsertedDateTime",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "getdate()");

            migrationBuilder.AddColumn<string>(
                name: "ModuleSection",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OperationId",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StepId",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "uniqueidentifier",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StepIndex",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "int",
                maxLength: 25,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndPointId",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "EndPointUrl",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "InsertedDateTime",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "ModuleSection",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "OperationId",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "StepId",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "StepIndex",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ResponseDateTime",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "datetime",
                nullable: false,
                defaultValueSql: "getdate()",
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldNullable: true,
                oldDefaultValueSql: "getdate()");
        }
    }
}
