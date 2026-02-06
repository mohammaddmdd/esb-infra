using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class FixChargeCardTransactionConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_BillPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                newName: "IX_ChargeCardTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_BillPaymentTransaction_TransactionDate",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                newName: "IX_ChargeCardTransaction_TransactionDate");

            migrationBuilder.RenameIndex(
                name: "IX_BillPaymentTransaction_RsCode",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                newName: "IX_ChargeCardTransaction_RsCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_ChargeCardTransaction_TransactionType",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                newName: "IX_BillPaymentTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeCardTransaction_TransactionDate",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                newName: "IX_BillPaymentTransaction_TransactionDate");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeCardTransaction_RsCode",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                newName: "IX_BillPaymentTransaction_RsCode");
        }
    }
}
