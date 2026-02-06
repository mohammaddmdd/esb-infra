using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddFiledInSatnaB2CTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReferenceNumber",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionChannel",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserReferenceNumber",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceNumber",
                schema: "Transaction",
                table: "SatnaB2CTransactions");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Transaction",
                table: "SatnaB2CTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionChannel",
                schema: "Transaction",
                table: "SatnaB2CTransactions");

            migrationBuilder.DropColumn(
                name: "UserReferenceNumber",
                schema: "Transaction",
                table: "SatnaB2CTransactions");
        }
    }
}
