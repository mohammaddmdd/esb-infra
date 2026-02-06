using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class EditCompleteSettlement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SettlementType",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_SettlementType",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "SettlementType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompleteSettlementTransaction_SettlementType",
                schema: "Transaction",
                table: "CompleteSettlementTransactions");

            migrationBuilder.DropColumn(
                name: "SettlementType",
                schema: "Transaction",
                table: "CompleteSettlementTransactions");
        }
    }
}
