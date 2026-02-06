using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class EditeTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionStories",
                schema: "Transaction");

            migrationBuilder.DropIndex(
                name: "IX_TransferCardTransaction_TrackingNumber",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_ModuleApiId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_ModuleId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_TransactionDate",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TransactionDate",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.AlterColumn<string>(
                name: "ApprovalCode",
                schema: "Transaction",
                table: "TransferCardTransactions",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceBin",
                schema: "Transaction",
                table: "TransferCardTransactions",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EsbResponseRsCode",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceObject",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestBody",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponseBody",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "Transaction",
                table: "Transactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TransactionKindReversed",
                schema: "Transaction",
                table: "Transactions",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionKindStep",
                schema: "Transaction",
                table: "Transactions",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDateTime",
                schema: "Transaction",
                table: "Transactions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_ApprovalCode",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "ApprovalCode");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_SourceBin",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "SourceBin");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_TrackingNumber",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "TrackingNumber",
                filter: "[TrackingNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_EsbResponseRsCode",
                schema: "Transaction",
                table: "Transactions",
                column: "EsbResponseRsCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ModuleApiId",
                schema: "Transaction",
                table: "Transactions",
                column: "ModuleApiId",
                filter: "[ModuleApiId] Is NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ModuleId",
                schema: "Transaction",
                table: "Transactions",
                column: "ModuleId",
                filter: "[ModuleId] Is NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_RequestDateTime",
                schema: "Transaction",
                table: "Transactions",
                column: "RequestDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_State",
                schema: "Transaction",
                table: "Transactions",
                column: "State");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_UpdatedDateTime",
                schema: "Transaction",
                table: "Transactions",
                column: "UpdatedDateTime");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TransferCardTransaction_ApprovalCode",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TransferCardTransaction_SourceBin",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TransferCardTransaction_TrackingNumber",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_EsbResponseRsCode",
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
                name: "IX_Transaction_RequestDateTime",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_State",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_UpdatedDateTime",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SourceBin",
                schema: "Transaction",
                table: "TransferCardTransactions");

            migrationBuilder.DropColumn(
                name: "EsbResponseRsCode",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ReferenceObject",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RequestBody",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ResponseBody",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TransactionKindReversed",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TransactionKindStep",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "UpdatedDateTime",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.AlterColumn<string>(
                name: "ApprovalCode",
                schema: "Transaction",
                table: "TransferCardTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransactionDate",
                schema: "Transaction",
                table: "Transactions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "TransactionStories",
                schema: "Transaction",
                columns: table => new
                {
                    TransactionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    EsbRequestZone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EsbResponseTimes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    ModuleId = table.Column<int>(type: "int", nullable: true),
                    ProxyResponseTimes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionStories", x => x.TransactionId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_TrackingNumber",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "TrackingNumber");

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
                name: "IX_Transaction_TransactionDate",
                schema: "Transaction",
                table: "Transactions",
                column: "TransactionDate");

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
        }
    }
}
