using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class CompleteIssueSecondCardTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Crmno",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaknaCode",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCardTransactions_CardNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "CardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_DepositNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "DepositNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCardTransactions_InsertDate",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCardTransactions_IsSuccess",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCardTransactions_RequestId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCardTransactions_TransactionType",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCardTransactions_CardNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TransferCardTransaction_DepositNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCardTransactions_InsertDate",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCardTransactions_IsSuccess",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCardTransactions_RequestId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCardTransactions_TransactionType",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropColumn(
                name: "Crmno",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropColumn(
                name: "MaknaCode",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");
        }
    }
}
