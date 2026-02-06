using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class UpdatePolPaymentOrderTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreditorFullName",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EffectiveDate",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentId",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurposeCode",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WithOutInquiry",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreditorFullName",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");

            migrationBuilder.DropColumn(
                name: "PurposeCode",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");

            migrationBuilder.DropColumn(
                name: "WithOutInquiry",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");
        }
    }
}
