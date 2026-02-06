using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class Edit_CompleteSettlement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchCode",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_BranchCode",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "BranchCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompleteSettlementTransaction_BranchCode",
                schema: "Transaction",
                table: "CompleteSettlementTransactions");

            migrationBuilder.DropColumn(
                name: "BranchCode",
                schema: "Transaction",
                table: "CompleteSettlementTransactions");
        }
    }
}
