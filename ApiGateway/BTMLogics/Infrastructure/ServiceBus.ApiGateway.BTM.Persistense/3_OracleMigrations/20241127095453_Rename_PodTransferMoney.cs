using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class Rename_PodTransferMoney : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PODTRANSFERMONEYEXTRAINFOTRANSACTIONS_PODTRANSFERMONEYTRANSACTRIONS_PODTRANSFERMONEYTRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS");

            migrationBuilder.DropForeignKey(
                name: "FK_PODTRANSFERMONEYTRANSACTRIONS_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PODTRANSFERMONEYTRANSACTRIONS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.RenameTable(
                name: "PODTRANSFERMONEYTRANSACTRIONS",
                schema: "TRANSACTION",
                newName: "PODTRANSFERMONEYTRANSACTIONS",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_UniqueId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_UniqueId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_ToolCodeType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_ToolCodeType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_SrcUserId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_SrcUserId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_RequestId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_ReferenceNumber",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_ReferenceNumber");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_IsSuccess",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_InsertDate",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_CreateDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_BaseDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_BaseDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransactrion_Amount",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                newName: "IX_PodTransferMoneyTransaction_Amount");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PODTRANSFERMONEYTRANSACTIONS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_PODTRANSFERMONEYEXTRAINFOTRANSACTIONS_PODTRANSFERMONEYTRANSACTIONS_PODTRANSFERMONEYTRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "PODTRANSFERMONEYTRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "PODTRANSFERMONEYTRANSACTIONS",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PODTRANSFERMONEYTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PODTRANSFERMONEYEXTRAINFOTRANSACTIONS_PODTRANSFERMONEYTRANSACTIONS_PODTRANSFERMONEYTRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS");

            migrationBuilder.DropForeignKey(
                name: "FK_PODTRANSFERMONEYTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PODTRANSFERMONEYTRANSACTIONS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS");

            migrationBuilder.RenameTable(
                name: "PODTRANSFERMONEYTRANSACTIONS",
                schema: "TRANSACTION",
                newName: "PODTRANSFERMONEYTRANSACTRIONS",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_UniqueId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_UniqueId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_ToolCodeType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_ToolCodeType");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_SrcUserId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_SrcUserId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_ReferenceNumber");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_BaseDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_PodTransferMoneyTransaction_Amount",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                newName: "IX_PodTransferMoneyTransactrion_Amount");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PODTRANSFERMONEYTRANSACTRIONS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_PODTRANSFERMONEYEXTRAINFOTRANSACTIONS_PODTRANSFERMONEYTRANSACTRIONS_PODTRANSFERMONEYTRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "PODTRANSFERMONEYTRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "PODTRANSFERMONEYTRANSACTRIONS",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PODTRANSFERMONEYTRANSACTRIONS_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID");
        }
    }
}
