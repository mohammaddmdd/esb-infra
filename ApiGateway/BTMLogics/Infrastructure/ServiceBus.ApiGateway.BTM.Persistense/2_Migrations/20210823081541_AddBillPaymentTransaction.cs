using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddBillPaymentTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BillPaymentTransactions",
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
                    BillIdentificationArg = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PaymentIdentificationArg = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DestCommandID = table.Column<int>(type: "int", nullable: true),
                    Terminal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MerchantCode = table.Column<int>(type: "int", nullable: true),
                    TerminalCode = table.Column<int>(type: "int", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    SeqNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_BillPaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillPaymentTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_BaseDateTime",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_CreateDateTime",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_DestCommandID",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "DestCommandID");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_InsertDate",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_IsSuccess",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_ReferenceNumber",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_RequestId",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_RsCode",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_SeqNumber",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "SeqNumber");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionDate",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionId",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransDate",
                schema: "Transaction",
                table: "BillPaymentTransactions",
                column: "TransDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BillPaymentTransactions",
                schema: "Transaction");
        }
    }
}
