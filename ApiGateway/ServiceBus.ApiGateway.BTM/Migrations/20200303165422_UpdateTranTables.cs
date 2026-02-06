using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class UpdateTranTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Error",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "Error",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.AlterColumn<int>(
                name: "RsCode",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RsCode",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "RsCode",
                schema: "Transaction",
                table: "IssueTransaction",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RsCode",
                schema: "Transaction",
                table: "ChargingTransactions",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "ChargingTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "ChargingTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "BillChargeTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "BillChargeTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                schema: "Transaction",
                table: "AssuranceTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "AssuranceTransactions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "RsCode",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.AlterColumn<string>(
                name: "RsCode",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<string>(
                name: "RsCode",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<string>(
                name: "RsCode",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "Error",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Error",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
