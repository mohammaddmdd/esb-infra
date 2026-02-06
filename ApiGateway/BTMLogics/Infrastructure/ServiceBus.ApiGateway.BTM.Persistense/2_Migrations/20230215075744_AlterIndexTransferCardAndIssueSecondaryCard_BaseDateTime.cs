using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AlterIndexTransferCardAndIssueSecondaryCard_BaseDateTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "BaseDateTime");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "BaseDateTime");
        }
    }
}
