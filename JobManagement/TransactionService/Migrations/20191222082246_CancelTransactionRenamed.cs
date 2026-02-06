using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class CancelTransactionRenamed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CancelTransaction_Transactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CancelTransaction",
                schema: "Transaction",
                table: "CancelTransaction");

            migrationBuilder.RenameTable(
                name: "CancelTransaction",
                schema: "Transaction",
                newName: "CancelTransactions",
                newSchema: "Transaction");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransaction_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions",
                newName: "IX_CancelTransactions_TransactionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CancelTransactions",
                schema: "Transaction",
                table: "CancelTransactions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CancelTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CancelTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CancelTransactions",
                schema: "Transaction",
                table: "CancelTransactions");

            migrationBuilder.RenameTable(
                name: "CancelTransactions",
                schema: "Transaction",
                newName: "CancelTransaction",
                newSchema: "Transaction");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransaction",
                newName: "IX_CancelTransaction_TransactionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CancelTransaction",
                schema: "Transaction",
                table: "CancelTransaction",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CancelTransaction_Transactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransaction",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
