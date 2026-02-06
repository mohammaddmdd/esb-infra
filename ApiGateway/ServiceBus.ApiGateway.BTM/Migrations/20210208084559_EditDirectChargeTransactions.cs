using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class EditDirectChargeTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TopUpType",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CompanyCode",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ChargeType",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "Amount",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                maxLength: 30,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "DirectChargingTransactions");

            migrationBuilder.AlterColumn<int>(
                name: "TopUpType",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CompanyCode",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ChargeType",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Amount",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);
        }
    }
}
