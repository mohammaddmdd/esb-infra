using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddEndPointAddressInTransactionDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "TransferCardTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "TopUpTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PayaTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "Notifications",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "FileTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CyberCardTransaction",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CommissionTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CharityPaymentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "AssuranceTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ScoreUsageTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "SatnaB2CTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "SatnaB2BTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "GetFollowCdTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "FileTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "DirectChargingTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CyberCardTransaction");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CommissionTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CharityPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ChargeCardTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "BillPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "BcpTopupTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "ArdTransactions");
        }
    }
}
