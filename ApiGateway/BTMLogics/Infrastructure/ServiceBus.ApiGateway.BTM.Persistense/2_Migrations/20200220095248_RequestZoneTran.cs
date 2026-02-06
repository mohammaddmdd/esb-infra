using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class RequestZoneTran : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "NotificationStories",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "Notifications",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "IssueTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargingTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BillChargeTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AssuranceTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "ArdTransactions");
        }
    }
}
