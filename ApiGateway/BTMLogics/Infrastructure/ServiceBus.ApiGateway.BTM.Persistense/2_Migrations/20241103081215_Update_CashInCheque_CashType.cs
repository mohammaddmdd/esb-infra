using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class Update_CashInCheque_CashType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CashType",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_CashType",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "CashType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CashInCheque_CashType",
                schema: "Transaction",
                table: "CashInChequeTransactions");

            migrationBuilder.DropColumn(
                name: "CashType",
                schema: "Transaction",
                table: "CashInChequeTransactions");
        }
    }
}
