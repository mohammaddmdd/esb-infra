using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class TranCreateDateTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "ReverseJobInfos",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "NotificationStories",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "Notifications",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "IssueTransaction",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "ChargingTransactions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "BillChargeTransactions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "AssuranceTransactions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "ArdTransactions");
        }
    }
}
