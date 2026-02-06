using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class Rename_PodTransferMoney : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_PPodTransferMoneyTransactrion_InsertDate",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PPodTransferMoneyTransaction_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_UniqueId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_UniqueId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_ToolCodeType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_ToolCodeType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_SrcUserId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_SrcUserId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_RequestId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_ReferenceNumber",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_ReferenceNumber");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_IsSuccess",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_Id",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_Id");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_CreateDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_BaseDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_BaseDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_Amount",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransaction_Amount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_PPodTransferMoneyTransaction_InsertDate",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PPodTransferMoneyTransactrion_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_UniqueId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_UniqueId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_TransactionType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_TransactionId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_ToolCodeType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_ToolCodeType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_SrcUserId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_SrcUserId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_RequestId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_ReferenceNumber",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_ReferenceNumber");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_IsSuccess",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_Id",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_Id");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_CreateDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_BaseDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_Amount",
                schema: "Transaction",
                table: "PodTransferMoneyTransactions",
                newName: "IX_PodTransferMoneyTransactrion_Amount");
        }
    }
}
