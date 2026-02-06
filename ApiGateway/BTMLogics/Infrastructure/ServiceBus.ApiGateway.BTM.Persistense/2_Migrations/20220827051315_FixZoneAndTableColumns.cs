using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class FixZoneAndTableColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "TransferCardTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "TransferCardTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "Transactions",
                type: "nvarchar(25)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "TopUpTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "TopUpTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "ReverseJobInfos",
                type: "nvarchar(25)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                type: "nvarchar(25)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PayaTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PayaTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "NotificationStories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "NotificationStories",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "Notifications",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "Notifications",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                type: "nvarchar(25)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExecutorZone",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CyberCardTransaction",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CyberCardTransaction",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CommissionTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CommissionTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CharityPaymentTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CharityPaymentTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "tinyint",
                nullable: true,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AddColumn<string>(
                name: "ExecutorZone",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AssuranceTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "AssuranceTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
               name: "RequestZone",
               schema: "Transaction",
               table: "FinalizePublishPromissoryTransactions",
               type: "int",
               nullable: true,
               oldClrType: typeof(int),
               oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                type: "nvarchar(25)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "SatnaB2CTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "SatnaB2BTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "ExecutorZone",
                schema: "Transaction",
                table: "EndpointRequestLogs");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "DirectChargingTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CyberCardTransaction");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CommissionTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "CharityPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ChargeCardTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "BillPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "BcpTopupTransactions");

            migrationBuilder.DropColumn(
                name: "ExecutorZone",
                schema: "Transaction",
                table: "AsyncRequests");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "TransferCardTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "Transactions",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "TopUpTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "ReverseJobInfos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "PayaTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "NotificationStories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "Notifications",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsbRequestZone",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CyberCardTransaction",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CommissionTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "CharityPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AsyncRequests",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AssuranceTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.RenameColumn(
               name: "DestinationZone",
               schema: "Transaction",
               table: "Notifications",
               newName: "ExecutorZone");

            migrationBuilder.AlterColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
