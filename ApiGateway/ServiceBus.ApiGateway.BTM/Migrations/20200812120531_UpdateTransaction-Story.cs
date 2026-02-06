using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class UpdateTransactionStory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EsbResponseTimes",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleApiId",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProxyResponseTimes",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestBody",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestDateTime",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestUrl",
                schema: "Transaction",
                table: "TransactionStories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EsbResponseTimes",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleApiId",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProxyResponseTimes",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestDateTime",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestUrl",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "ReverseJobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleApiId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestUrl",
                schema: "Transaction",
                table: "ReverseJobInfos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "EsbResponseTimes",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "ModuleApiId",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "ProxyResponseTimes",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "RequestBody",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "RequestDateTime",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "RequestUrl",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropColumn(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "EsbResponseTimes",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ModuleApiId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ProxyResponseTimes",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RequestDateTime",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RequestUrl",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "ModuleApiId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "RequestUrl",
                schema: "Transaction",
                table: "ReverseJobInfos");
        }
    }
}
