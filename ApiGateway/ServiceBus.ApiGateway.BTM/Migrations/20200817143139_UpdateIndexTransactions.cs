using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class UpdateIndexTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "Index_TransactionId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "Index_TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropIndex(
                name: "Index_Serial",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.RenameIndex(
                name: "Index_TransactionDate",
                schema: "Transaction",
                table: "Transactions",
                newName: "IX_Transaction_TransactionDate");

            migrationBuilder.RenameIndex(
                name: "TopUpTransactions_TransactionId",
                schema: "Transaction",
                table: "TopUpTransactions",
                newName: "IX_TopUpTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "SatnaTransactions_TransactionId",
                schema: "Transaction",
                table: "SatnaTransactions",
                newName: "IX_SatnaTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "Index_TransactionId",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                newName: "IX_ProxyReverseTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "PayaTransactions_Tid",
                schema: "Transaction",
                table: "PayaTransactions",
                newName: "IX_PayaTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "NotificationStories_RetryCount",
                schema: "Transaction",
                table: "NotificationStories",
                newName: "IX_NotificationStory_RetryCount");

            migrationBuilder.RenameIndex(
                name: "Notifications_RetryCount",
                schema: "Transaction",
                table: "Notifications",
                newName: "IX_Notification_RetryCount");

            migrationBuilder.RenameIndex(
                name: "Index_NotifKind",
                schema: "Transaction",
                table: "Notifications",
                newName: "IX_Notification_NotifKind");

            migrationBuilder.RenameIndex(
                name: "IssueTransaction_Tid",
                schema: "Transaction",
                table: "IssueTransaction",
                newName: "IX_IssueTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "InstallmentPaymentTransactions_Tid",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                newName: "IX_InstallmentPaymentTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                newName: "IX_ChequeWithrawTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "ChequeWithrawTransactions_Tid",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                newName: "IX_ChequeWithrawTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "ChargingTransactions_Tid",
                schema: "Transaction",
                table: "ChargingTransactions",
                newName: "IX_ChargingTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "BillChargeTransactions_Tid",
                schema: "Transaction",
                table: "BillChargeTransactions",
                newName: "IX_BillChargeTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "AssuranceTransactions_Tid",
                schema: "Transaction",
                table: "AssuranceTransactions",
                newName: "IX_AssuranceTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                newName: "IX_AssuranceEditTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "AssuranceEditTransactions_Tid",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                newName: "IX_AssuranceEditTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "ArdTransactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                newName: "IX_ArdTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "ArdTransactions_TokenId",
                schema: "Transaction",
                table: "ArdTransactions",
                newName: "IX_ArdTransaction_TokenId");

            migrationBuilder.AlterColumn<string>(
                name: "BillSerialNumber",
                schema: "Transaction",
                table: "IssueTransaction",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TraceNo",
                schema: "Transaction",
                table: "ChargingTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNo",
                schema: "Transaction",
                table: "ChargingTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProductItems",
                schema: "Transaction",
                table: "ChargingTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Guid",
                schema: "Transaction",
                table: "ChargingTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TraceNo",
                schema: "Transaction",
                table: "BillChargeTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNo",
                schema: "Transaction",
                table: "BillChargeTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Guid",
                schema: "Transaction",
                table: "BillChargeTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BillId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Serial",
                schema: "Transaction",
                table: "AssuranceTransactions",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TokenId",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransactionStory_InsertDate",
                schema: "Transaction",
                table: "TransactionStories",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionStory_ModuleApiId",
                schema: "Transaction",
                table: "TransactionStories",
                column: "ModuleApiId",
                filter: "[ModuleApiId] != 0 ");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionStory_ModuleId",
                schema: "Transaction",
                table: "TransactionStories",
                column: "ModuleId",
                filter: "[ModuleId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionStory_UpdatedDate",
                schema: "Transaction",
                table: "TransactionStories",
                column: "UpdatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_InsertDate",
                schema: "Transaction",
                table: "Transactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ModuleApiId",
                schema: "Transaction",
                table: "Transactions",
                column: "ModuleApiId",
                filter: "[ModuleApiId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ModuleId",
                schema: "Transaction",
                table: "Transactions",
                column: "ModuleId",
                filter: "[ModuleId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_InsertDate",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_IsSuccess",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_TransactionType",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_TransactionType",
                schema: "Transaction",
                table: "SatnaTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_InsertDate",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_ModuleApiId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "ModuleApiId",
                filter: "[ModuleApiId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_ModuleId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "ModuleId",
                filter: "[ModuleId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_RetryCount",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "RetryCount");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_TransactionId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyReverseTransaction_InsertDate",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_InsertDate",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_IsSuccess",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_TransactionType",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_InsertDate",
                schema: "Transaction",
                table: "NotificationStories",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_NotifKind",
                schema: "Transaction",
                table: "NotificationStories",
                column: "NotifKind");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_InsertDate",
                schema: "Transaction",
                table: "Notifications",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_BillSerialNumber",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "BillSerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_InsertDate",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_IsSuccess",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_TransactionType",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_InsertDate",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_IsSuccess",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_InsertDate",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_IsSuccess",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "TransactionCode",
                filter: "[TransactionCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_Guid",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "Guid",
                filter: "[Guid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_InsertDate",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_IsSuccess",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_ProductItems",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "ProductItems",
                filter: "[ProductItems] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_ReferenceNo",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "ReferenceNo",
                filter: "[ReferenceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_TraceNo",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "TraceNo",
                filter: "[TraceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_TransactionType",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_Multi",
                schema: "Transaction",
                table: "ChargingTransactions",
                columns: new[] { "Guid", "TraceNo", "ReferenceNo" });

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_BillId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "BillId",
                filter: "[BillId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_Guid",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "Guid",
                filter: "[Guid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_InsertDate",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_IsSuccess",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_PaymentId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "PaymentId",
                filter: "[PaymentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_ReferenceNo",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "ReferenceNo",
                filter: "[ReferenceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_TraceNo",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "TraceNo",
                filter: "[TraceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_TransactionType",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_multi",
                schema: "Transaction",
                table: "BillChargeTransactions",
                columns: new[] { "Guid", "TraceNo", "ReferenceNo", "BillId", "PaymentId" });

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_InsertDate",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_IsSuccess",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_Serial",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "Serial",
                filter: "[Serial] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_TransactionType",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_InsertDate",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_IsSuccess",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_Serial",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "Serial",
                filter: "[Serial] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_InsertDate",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_IsSuccess",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_State",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "State");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_TransactionType",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoice_TokenId",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                column: "TokenId");

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoice_TransactionId",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoice_TransferState",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                column: "TransferState");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TransactionStory_InsertDate",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropIndex(
                name: "IX_TransactionStory_ModuleApiId",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropIndex(
                name: "IX_TransactionStory_ModuleId",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropIndex(
                name: "IX_TransactionStory_UpdatedDate",
                schema: "Transaction",
                table: "TransactionStories");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_InsertDate",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_ModuleApiId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_ModuleId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_InsertDate",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_IsSuccess",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TopUpTransaction_TransactionType",
                schema: "Transaction",
                table: "TopUpTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SatnaTransaction_TransactionType",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ReverseJobInfo_InsertDate",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropIndex(
                name: "IX_ReverseJobInfo_ModuleApiId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropIndex(
                name: "IX_ReverseJobInfo_ModuleId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropIndex(
                name: "IX_ReverseJobInfo_RetryCount",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropIndex(
                name: "IX_ReverseJobInfo_TransactionId",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropIndex(
                name: "IX_ProxyReverseTransaction_InsertDate",
                schema: "Transaction",
                table: "ProxyReverseTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SatnaTransaction_InsertDate",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SatnaTransaction_IsSuccess",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PayaTransaction_TransactionType",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropIndex(
                name: "IX_NotificationStory_InsertDate",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropIndex(
                name: "IX_NotificationStory_NotifKind",
                schema: "Transaction",
                table: "NotificationStories");

            migrationBuilder.DropIndex(
                name: "IX_Notification_InsertDate",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_IssueTransaction_BillSerialNumber",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropIndex(
                name: "IX_IssueTransaction_InsertDate",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropIndex(
                name: "IX_IssueTransaction_IsSuccess",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropIndex(
                name: "IX_IssueTransaction_TransactionType",
                schema: "Transaction",
                table: "IssueTransaction");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentPaymentTransaction_InsertDate",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentPaymentTransaction_IsSuccess",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChequeWithrawTransaction_InsertDate",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChequeWithrawTransaction_IsSuccess",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChequeWithrawTransaction_TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_Guid",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_InsertDate",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_IsSuccess",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_ProductItems",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_ReferenceNo",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_TraceNo",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ChargingTransaction_TransactionType",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_Multi",
                schema: "Transaction",
                table: "ChargingTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_BillId",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_Guid",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_InsertDate",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_IsSuccess",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_PaymentId",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_ReferenceNo",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_TraceNo",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_TransactionType",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_BillChargeTransaction_multi",
                schema: "Transaction",
                table: "BillChargeTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceTransaction_InsertDate",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceTransaction_IsSuccess",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceTransaction_Serial",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceTransaction_TransactionType",
                schema: "Transaction",
                table: "AssuranceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceEditTransaction_InsertDate",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceEditTransaction_IsSuccess",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AssuranceEditTransaction_Serial",
                schema: "Transaction",
                table: "AssuranceEditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransaction_InsertDate",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransaction_IsSuccess",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransaction_State",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransaction_TransactionType",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdPaymentInvoice_TokenId",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.DropIndex(
                name: "IX_ArdPaymentInvoice_TransactionId",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.DropIndex(
                name: "IX_ArdPaymentInvoice_TransferState",
                schema: "dbo",
                table: "ArdPaymentInvoices");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_TransactionDate",
                schema: "Transaction",
                table: "Transactions",
                newName: "Index_TransactionDate");

            migrationBuilder.RenameIndex(
                name: "IX_TopUpTransaction_TransactionId",
                schema: "Transaction",
                table: "TopUpTransactions",
                newName: "TopUpTransactions_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_SatnaTransaction_TransactionId",
                schema: "Transaction",
                table: "SatnaTransactions",
                newName: "SatnaTransactions_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_ProxyReverseTransaction_TransactionId",
                schema: "Transaction",
                table: "ProxyReverseTransactions",
                newName: "Index_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_PayaTransaction_TransactionId",
                schema: "Transaction",
                table: "PayaTransactions",
                newName: "PayaTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationStory_RetryCount",
                schema: "Transaction",
                table: "NotificationStories",
                newName: "NotificationStories_RetryCount");

            migrationBuilder.RenameIndex(
                name: "IX_Notification_RetryCount",
                schema: "Transaction",
                table: "Notifications",
                newName: "Notifications_RetryCount");

            migrationBuilder.RenameIndex(
                name: "IX_Notification_NotifKind",
                schema: "Transaction",
                table: "Notifications",
                newName: "Index_NotifKind");

            migrationBuilder.RenameIndex(
                name: "IX_IssueTransaction_TransactionId",
                schema: "Transaction",
                table: "IssueTransaction",
                newName: "IssueTransaction_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_InstallmentPaymentTransaction_TransactionId",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                newName: "InstallmentPaymentTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_ChequeWithrawTransaction_TransactionType",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                newName: "Index_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_ChequeWithrawTransaction_TransactionId",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                newName: "ChequeWithrawTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_ChargingTransaction_TransactionId",
                schema: "Transaction",
                table: "ChargingTransactions",
                newName: "ChargingTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_BillChargeTransaction_TransactionId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                newName: "BillChargeTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_AssuranceTransaction_TransactionId",
                schema: "Transaction",
                table: "AssuranceTransactions",
                newName: "AssuranceTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_AssuranceEditTransaction_TransactionType",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                newName: "Index_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_AssuranceEditTransaction_TransactionId",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                newName: "AssuranceEditTransactions_Tid");

            migrationBuilder.RenameIndex(
                name: "IX_ArdTransaction_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                newName: "ArdTransactions_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_ArdTransaction_TokenId",
                schema: "Transaction",
                table: "ArdTransactions",
                newName: "ArdTransactions_TokenId");

            migrationBuilder.AlterColumn<string>(
                name: "BillSerialNumber",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TraceNo",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNo",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProductItems",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Guid",
                schema: "Transaction",
                table: "ChargingTransactions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TraceNo",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNo",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Guid",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BillId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Serial",
                schema: "Transaction",
                table: "AssuranceTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TokenId",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "Index_TransactionId",
                schema: "Transaction",
                table: "Transactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "TransactionCode");

            migrationBuilder.CreateIndex(
                name: "Index_Serial",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "Serial");
        }
    }
}
