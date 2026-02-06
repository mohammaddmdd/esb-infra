using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class TransactionUserClaim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "USERCLAIM",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "USERCLAIM",
                schema: "TRANSACTION",
                table: "TRANSACTIONS");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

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
