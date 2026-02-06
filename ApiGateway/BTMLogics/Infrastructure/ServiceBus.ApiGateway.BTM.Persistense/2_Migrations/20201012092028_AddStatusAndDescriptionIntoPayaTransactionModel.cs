using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddStatusAndDescriptionIntoPayaTransactionModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Transaction",
                table: "PayaTransactions");
        }
    }
}
