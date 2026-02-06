using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddCurrencyExchangeTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_TransactionType",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_TransactionId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_RsCode",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RsCode");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_RequestId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_IsSuccess",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_InsertDate",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_CancelTransferPayaTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CurrencyExchangeRequestAndGetResponseTransaction_BaseDateTime");

            migrationBuilder.CreateTable(
                name: "CurrencyExchangeTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExchangeType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ReceivedExchangeRate = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PaymentExchangeRate = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ReceivedCurrencyAmount = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PaymentCurrencyAmount = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SourceReceivedType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SourcePaymentType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SourceReceivedNumber = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SourcePaymentNumber = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrencyExchangeTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CurrencyExchangeTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransactions_TransactionId",
                schema: "Transaction",
                table: "CurrencyExchangeTransactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CurrencyExchangeTransactions",
                schema: "Transaction");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionType",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_TransactionType");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_TransactionId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_TransactionId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RsCode",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_RsCode");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_RequestId",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_RequestId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_IsSuccess",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_IsSuccess");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_InsertDate",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_InsertDate");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_CreateDateTime");

            migrationBuilder.RenameIndex(
                name: "IX_CurrencyExchangeRequestAndGetResponseTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CancelTransferPayaTransaction",
                newName: "IX_CancelTransferPayaTransaction_BaseDateTime");
        }
    }
}
