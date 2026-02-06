using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class ArdPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TokenId",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationTime",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenId",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "ExpirationTime",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "dbo",
                table: "ArdPaymentInvoices");
        }
    }
}
