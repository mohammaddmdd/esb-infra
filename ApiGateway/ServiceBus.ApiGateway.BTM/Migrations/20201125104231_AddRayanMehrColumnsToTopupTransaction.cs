using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddRayanMehrColumnsToTopupTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EchargeId",
                schema: "Transaction",
                table: "TopUpTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceId",
                schema: "Transaction",
                table: "TopUpTransactions",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserTid",
                schema: "Transaction",
                table: "TopUpTransactions",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_ReferenceId",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "ReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_UserTid",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "UserTid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_ReferenceId",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_UserTid",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "EchargeId",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "UserTid",
                schema: "Transaction",
                table: "TopUpTransactions");
        }
    }
}
