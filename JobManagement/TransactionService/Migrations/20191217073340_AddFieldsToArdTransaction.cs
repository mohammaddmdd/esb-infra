using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class AddFieldsToArdTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSuccess",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RsCode",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionCode",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "IsSuccess",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "RsCode",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionCode",
                schema: "Transaction",
                table: "ArdTransactions");
        }
    }
}
