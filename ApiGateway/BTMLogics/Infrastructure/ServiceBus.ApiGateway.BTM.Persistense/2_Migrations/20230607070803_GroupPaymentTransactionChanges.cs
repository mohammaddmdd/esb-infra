using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class GroupPaymentTransactionChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CallBackUrl",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "DateTime",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "ErrorFileSize",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "TotalCommissionACHAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "TotalCommissionSatnaAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.RenameColumn(
                name: "IsValidChecksum",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                newName: "IsAutoVerify");

            migrationBuilder.RenameColumn(
                name: "FileSize",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                newName: "ThresholdAmount");

            migrationBuilder.RenameColumn(
                name: "ErrorFilePath",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                newName: "RecordErrorsList");

            migrationBuilder.AlterColumn<string>(
                name: "Checksum",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AutoContinue",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ErrorCount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobState",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AutoContinue",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "ErrorCount",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "FileName",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "JobState",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "RetryCount",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.RenameColumn(
                name: "ThresholdAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                newName: "FileSize");

            migrationBuilder.RenameColumn(
                name: "RecordErrorsList",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                newName: "ErrorFilePath");

            migrationBuilder.RenameColumn(
                name: "IsAutoVerify",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                newName: "IsValidChecksum");

            migrationBuilder.AlterColumn<string>(
                name: "Checksum",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CallBackUrl",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateTime",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ErrorFileSize",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCommissionACHAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCommissionSatnaAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "decimal(18,2)",
                nullable: true);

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
