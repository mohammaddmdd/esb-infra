using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddIsDirectVerifyPayaSatna : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDirectVerify",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDirectVerify",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDirectVerify",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "IsDirectVerify",
                schema: "Transaction",
                table: "PayaTransactions");
        }
    }
}
