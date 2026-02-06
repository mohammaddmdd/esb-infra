using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddLocationToInstallmentPaymentTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");
        }
    }
}
