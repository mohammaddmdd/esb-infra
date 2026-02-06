using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddChargeTopupPaymentTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChargeTopupPaymentTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaskCardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EncryptCardNumber = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    HashCardNumber = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Terminal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MerchantCode = table.Column<long>(type: "bigint", nullable: true),
                    TerminalCode = table.Column<int>(type: "int", nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CardAmount = table.Column<int>(type: "int", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CardHolderMobileNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppName = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChargeCompany = table.Column<int>(type: "int", nullable: true),
                    VerifyIndex = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SeqNumber = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TransDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnqReferenceNumber = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: false),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeTopupPaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeTopupPaymentTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_CreateDateTime",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_InsertDate",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_IsSuccess",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_ReferenceNumber",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_RequestId",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_RsCode",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_SeqNumber",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "SeqNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_TransactionId",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_TransDate",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "TransDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_UnqReferenceNumber",
                schema: "Transaction",
                table: "ChargeTopupPaymentTransactions",
                column: "UnqReferenceNumber");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChargeTopupPaymentTransactions",
                schema: "Transaction");
        }
    }
}
