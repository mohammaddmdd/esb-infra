using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddReqIdToAllTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceObject",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "TransferCardTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "Transactions",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReversedObject",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "TopUpTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "SatnaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "SatnaTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "PayaTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "NotificationStories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "NotificationStories",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "Notifications",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "Notifications",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "IssueTransaction",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "ChargingTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "AssuranceTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RsCode",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FlowIndex",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "ArdTransactions",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_RequestId",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_RequestId",
                schema: "Transaction",
                table: "Transactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_RequestId",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_ActivationDateTime",
                schema: "Transaction",
                table: "SatnaTransactions",
                column: "ActivationDateTime",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_RequestId",
                schema: "Transaction",
                table: "SatnaTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_RequestId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyReverseTransaction_RequestId",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_ActivationDateTime",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "ActivationDateTime",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_RequestId",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_ActivationDateTime",
                schema: "Transaction",
                table: "NotificationStories",
                column: "ActivationDateTime",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_RequestId",
                schema: "Transaction",
                table: "NotificationStories",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_ActivationDateTime",
                schema: "Transaction",
                table: "Notifications",
                column: "ActivationDateTime",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_RequestId",
                schema: "Transaction",
                table: "Notifications",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_RequestId",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_RequestId",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_RequestId",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_RequestId",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_RequestId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_RequestId",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_RequestId",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_RequestId",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "RequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TransferCardTransaction_RequestId",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_RequestId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_RequestId",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SatnaTransaction_ActivationDateTime",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SatnaTransaction_RequestId",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ReverseJobInfo_RequestId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropIndex(
                name: "IX_ProxyReverseTransaction_RequestId",
                schema: "Transaction",
                table: "ProxyReverseTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PayaTransaction_ActivationDateTime",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PayaTransaction_RequestId",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_NotificationStory_ActivationDateTime",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropIndex(
                name: "IX_NotificationStory_RequestId",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropIndex(
                name: "IX_Notification_ActivationDateTime",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notification_RequestId",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_IssueTransaction_RequestId",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentPaymentTransaction_RequestId",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChequeWithrawTransaction_RequestId",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_RequestId",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_RequestId",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceTransaction_RequestId",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceEditTransaction_RequestId",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransaction_RequestId",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropColumn(
                name: "ReversedObject",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropColumn(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "ProxyReverseTransactions");

            migrationBuilder.DropColumn(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropColumn(
                name: "ActivationDateTime",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropColumn(
                name: "FlowIndex",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.AlterColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceObject",
                schema: "Transaction",
                table: "Transactions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RsCode",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(int));
        }
    }
}
