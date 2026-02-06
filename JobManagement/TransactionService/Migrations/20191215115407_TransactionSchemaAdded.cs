using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class TransactionSchemaAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Transaction");

            migrationBuilder.RenameTable(
                name: "Transactions",
                newName: "Transactions",
                newSchema: "Transaction");

            migrationBuilder.RenameTable(
                name: "CoreTransactions",
                newName: "CoreTransactions",
                newSchema: "Transaction");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Transactions",
                schema: "Transaction",
                newName: "Transactions");

            migrationBuilder.RenameTable(
                name: "CoreTransactions",
                schema: "Transaction",
                newName: "CoreTransactions");
        }
    }
}
