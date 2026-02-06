using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class MaxLengthSetForTransactionId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                schema: "Transaction",
                table: "CoreTransactions",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                schema: "Transaction",
                table: "CancelTransactions",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "Transaction",
                table: "CoreTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "Transaction",
                table: "CancelTransactions");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
