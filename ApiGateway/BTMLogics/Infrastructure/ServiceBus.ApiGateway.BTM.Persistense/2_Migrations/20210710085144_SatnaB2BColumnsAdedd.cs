using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class SatnaB2BColumnsAdedd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Branch",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionCode",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Branch",
                schema: "Transaction",
                table: "SatnaB2BTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionCode",
                schema: "Transaction",
                table: "SatnaB2BTransactions");
        }
    }
}
