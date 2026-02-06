using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class ArdTransactionsRenamed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArdTransaction_Transactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArdTransaction",
                schema: "Transaction",
                table: "ArdTransaction");

            migrationBuilder.RenameTable(
                name: "ArdTransaction",
                schema: "Transaction",
                newName: "ArdTransactions",
                newSchema: "Transaction");

            migrationBuilder.RenameIndex(
                name: "IX_ArdTransaction_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                newName: "IX_ArdTransactions_TransactionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArdTransactions",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ArdTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArdTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArdTransactions",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.RenameTable(
                name: "ArdTransactions",
                schema: "Transaction",
                newName: "ArdTransaction",
                newSchema: "Transaction");

            migrationBuilder.RenameIndex(
                name: "IX_ArdTransactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransaction",
                newName: "IX_ArdTransaction_TransactionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArdTransaction",
                schema: "Transaction",
                table: "ArdTransaction",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ArdTransaction_Transactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransaction",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
