using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class UpdateCurrencyExchangeTransactionIndexs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeTransactions_TransactionId",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                newName: "IX_CurrencyExchangeTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionType",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RsCode",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_RsCode");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RequestId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_IsSuccess",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_InsertDate",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_InsertDate",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_IsSuccess",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_RequestId",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_RsCode",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_TransactionType",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_InsertDate",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_IsSuccess",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_RequestId",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_RsCode",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CurrencyExchangeTransaction_TransactionType",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeTransaction_TransactionId",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                newName: "IX_CurrencyExchangeTransactions_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_TransactionType",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_TransactionId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_RsCode",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RsCode");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_RequestId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_IsSuccess",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_InsertDate",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_BaseDateTime");
        }
    }
}
