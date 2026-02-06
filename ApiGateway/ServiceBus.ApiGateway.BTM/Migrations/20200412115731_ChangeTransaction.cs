using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class ChangeTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Irreversible",
                schema: "Transaction",
                table: "Transactions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentTimeout",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SkipFailedReverse",
                schema: "Transaction",
                table: "Transactions",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Irreversible",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "PaymentTimeout",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SkipFailedReverse",
                schema: "Transaction",
                table: "Transactions");
        }
    }
}
