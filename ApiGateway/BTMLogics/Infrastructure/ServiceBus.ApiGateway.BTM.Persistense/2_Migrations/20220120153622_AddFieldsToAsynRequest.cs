using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddFieldsToAsynRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.AddColumn<string>(
                name: "RequestBody",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcceptableRsCodes",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AsyncQAddress",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastTryTime",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "MaxTryTime",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "QueueRequest",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptableRsCodes",
                schema: "Transaction",
                table: "AsyncRequests");

            migrationBuilder.DropColumn(
                name: "AsyncQAddress",
                schema: "Transaction",
                table: "AsyncRequests");

            migrationBuilder.DropColumn(
                name: "LastTryTime",
                schema: "Transaction",
                table: "AsyncRequests");

            migrationBuilder.DropColumn(
                name: "MaxTryTime",
                schema: "Transaction",
                table: "AsyncRequests");

            migrationBuilder.DropColumn(
                name: "QueueRequest",
                schema: "Transaction",
                table: "AsyncRequests");

            migrationBuilder.DropColumn(
                name: "RetryCount",
                schema: "Transaction",
                table: "AsyncRequests");         

            migrationBuilder.DropColumn(
                name: "RequestBody",
                schema: "Transaction",
                table: "AsyncRequests");

            
        }
    }
}

