using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class ChangeSatnaTransactionOracle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "ISAUTOVERIFY",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "NUMBER(1)");

            migrationBuilder.AddColumn<bool>(
                name: "AUTOCONFIRMREQUEST",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);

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
                name: "AUTOCONFIRMREQUEST",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.AlterColumn<bool>(
                name: "ISAUTOVERIFY",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "NUMBER(1)",
                oldNullable: true);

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
