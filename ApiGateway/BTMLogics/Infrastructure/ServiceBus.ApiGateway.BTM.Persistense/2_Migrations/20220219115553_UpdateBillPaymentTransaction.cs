using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class UpdateBillPaymentTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppName",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUndefinedBill",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PinBlock",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Track2",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                schema: "Transaction",
                table: "BillPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "AppName",
                schema: "Transaction",
                table: "BillPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "IsUndefinedBill",
                schema: "Transaction",
                table: "BillPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "PinBlock",
                schema: "Transaction",
                table: "BillPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "Track2",
                schema: "Transaction",
                table: "BillPaymentTransactions");
        }
    }
}
