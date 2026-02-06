using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddTblChargeCardTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChargeCardTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaskCardNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EncryptCardNumber = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    HashCardNumber = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DestCommandID = table.Column<int>(type: "int", nullable: true),
                    Terminal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MerchantCode = table.Column<int>(type: "int", nullable: true),
                    TerminalCode = table.Column<int>(type: "int", nullable: true),
                    VoucherType = table.Column<int>(type: "int", nullable: true),
                    CardAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SeqNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SeqCounter = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CardPin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CardSerial = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CardRealAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ChargeCardTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeCardTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_RsCode",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionDate",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_CreateDateTime",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_InsertDate",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_IsSuccess",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_ReferenceNumber",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_RequestId",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_SeqNumber",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "SeqNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_TransactionId",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_TransDate",
                schema: "Transaction",
                table: "ChargeCardTransactions",
                column: "TransDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChargeCardTransactions",
                schema: "Transaction");
        }
    }
}
