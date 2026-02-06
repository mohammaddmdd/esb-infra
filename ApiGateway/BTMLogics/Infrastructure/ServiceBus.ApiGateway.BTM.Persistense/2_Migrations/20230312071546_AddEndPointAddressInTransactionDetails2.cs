using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddEndPointAddressInTransactionDetails2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "dbo",
                table: "ArdPaymentInvoices");
        }
    }
}
