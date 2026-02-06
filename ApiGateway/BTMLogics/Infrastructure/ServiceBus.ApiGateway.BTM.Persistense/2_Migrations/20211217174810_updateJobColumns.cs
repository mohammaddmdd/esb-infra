using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class updateJobColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "IsSendToQueue",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationMessageDateTime",
                schema: "Transaction",
                table: "ReverseJobInfos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationMessageDateTime",
                schema: "Transaction",
                table: "Notifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationMessageDateTime",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpirationMessageDateTime",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "ExpirationMessageDateTime",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "ExpirationMessageDateTime",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.AddColumn<bool>(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "ReverseJobInfos",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "Notifications",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSendToQueue",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                type: "bit",
                nullable: true);
        }
    }
}
