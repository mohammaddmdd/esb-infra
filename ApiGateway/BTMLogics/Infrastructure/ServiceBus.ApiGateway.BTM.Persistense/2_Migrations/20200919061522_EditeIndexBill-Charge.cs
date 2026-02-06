using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class EditeIndexBillCharge : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_Multi",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_multi",
                schema: "Transaction",
                table: "BillChargeTransactions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_Multi",
                schema: "Transaction",
                table: "ChargingTransactions",
                columns: new[] { "Guid", "TraceNo", "ReferenceNo" });

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_multi",
                schema: "Transaction",
                table: "BillChargeTransactions",
                columns: new[] { "Guid", "TraceNo", "ReferenceNo", "BillId", "PaymentId" });
        }
    }
}
