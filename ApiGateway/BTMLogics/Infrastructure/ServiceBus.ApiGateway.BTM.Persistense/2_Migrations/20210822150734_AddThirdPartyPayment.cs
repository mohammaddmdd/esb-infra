using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddThirdPartyPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ThirdPartyPaymentTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MerchantCode = table.Column<int>(type: "int", nullable: false),
                    TerminalCode = table.Column<int>(type: "int", nullable: false),
                    MaskCardNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    HashCardNumber = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    EncryptCardNumber = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Company = table.Column<int>(type: "int", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Terminal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AppName = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CardHolderMobileNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_ThirdPartyPaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyPaymentTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_CreateDateTime",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_InsertDate",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_IsSuccess",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_ReferenceNumber",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_RequestId",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_RsCode",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_SeqNumber",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "SeqNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_TransactionDate",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_TransactionId",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_TransactionType",
                schema: "Transaction",
                table: "ThirdPartyPaymentTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThirdPartyPaymentTransactions",
                schema: "Transaction");
        }
    }
}
