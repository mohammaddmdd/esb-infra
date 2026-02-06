using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddReturnOnlyCommissionAmountToCommissionTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.AddColumn<bool>(
                name: "ReturnOnlyCommissionAmount",
                schema: "Transaction",
                table: "CommissionTransactions",
                type: "BIT",
                maxLength: 1,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReturnOnlyCommissionAmount",
                schema: "Transaction",
                table: "CommissionTransactions");

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }
    }
}
