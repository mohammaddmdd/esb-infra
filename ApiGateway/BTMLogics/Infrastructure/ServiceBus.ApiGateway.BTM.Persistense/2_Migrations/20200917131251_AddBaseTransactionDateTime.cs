using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddBaseTransactionDateTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCardTransactions_TransactionType",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCardTransactions_TransactionId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCardTransactions_RequestId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCardTransactions_IsSuccess",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCardTransactions_InsertDate",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_TransferCardTransaction_DepositNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_DepositNumber");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCardTransactions_CardNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCard_CardNumber");

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "TransferCardTransactions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReusedCount",
                schema: "Transaction",
                table: "Transactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "TopUpTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "NotificationStories",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "Notifications",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "IssueTransaction",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "ChargingTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "BillChargeTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "AssuranceTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_BaseDateTime",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_BaseDateTime",
                schema: "Transaction",
                table: "SatnaTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_BaseDateTime",
                schema: "Transaction",
                table: "NotificationStories",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_BaseDateTime",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_BaseDateTime",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_BaseDateTime",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_BaseDateTime",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_BaseDateTime",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "BaseDateTime");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_BaseDateTime",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SatnaTransaction_BaseDateTime",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PayaTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_NotificationStory_BaseDateTime",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropIndex(
                name: "IX_IssueTransaction_BaseDateTime",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentPaymentTransaction_BaseDateTime",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChequeWithrawTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_BaseDateTime",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceTransaction_BaseDateTime",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceEditTransaction_BaseDateTime",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropColumn(
                name: "ReusedCount",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropColumn(
                name: "BaseDateTime",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_TransactionType",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCardTransactions_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_TransactionId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCardTransactions_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_RequestId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCardTransactions_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_IsSuccess",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCardTransactions_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_InsertDate",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCardTransactions_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_DepositNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_TransferCardTransaction_DepositNumber");

            migrationBuilder.RenameIndex(
                name: "IX_IssueSecondaryCard_CardNumber",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                newName: "IX_IssueSecondaryCardTransactions_CardNumber");
        }
    }
}
