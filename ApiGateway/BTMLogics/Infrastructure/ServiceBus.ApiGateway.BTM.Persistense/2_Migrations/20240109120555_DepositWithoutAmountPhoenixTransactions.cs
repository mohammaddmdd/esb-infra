using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class DepositWithoutAmountPhoenixTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubSystem",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions");

            migrationBuilder.AddColumn<string>(
                name: "DepositTraceNumber",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DueDate",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Port",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WithdrawTraceNumber",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepositTraceNumber",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions");

            migrationBuilder.DropColumn(
                name: "DueDate",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions");

            migrationBuilder.DropColumn(
                name: "Port",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions");

            migrationBuilder.DropColumn(
                name: "WithdrawTraceNumber",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions");

            migrationBuilder.AddColumn<string>(
                name: "SubSystem",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
