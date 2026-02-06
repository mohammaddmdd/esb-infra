using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class BillSerialNumberAdded1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BillSerialNumber",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryBillSerialNumber",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BillSerialNumber",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "SecondaryBillSerialNumber",
                schema: "Transaction",
                table: "ArdTransactions");
        }
    }
}
