using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AlterPinChargeVouchersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Serial",
                schema: "Transaction",
                table: "PinChargeVouchers",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Pin",
                schema: "Transaction",
                table: "PinChargeVouchers",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.DropIndex(
                name: "IX_PinChargeVoucher_Pin",
                schema: "Transaction",
                table: "PinChargeVouchers");

            migrationBuilder.DropIndex(
                name: "IX_PinChargeVoucher_Serial",
                schema: "Transaction",
                table: "PinChargeVouchers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_Pin",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "Pin");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_Serial",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "Serial");

            migrationBuilder.AlterColumn<string>(
                name: "Serial",
                schema: "Transaction",
                table: "PinChargeVouchers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Pin",
                schema: "Transaction",
                table: "PinChargeVouchers",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 2000,
                oldNullable: true);

        }
    }
}
