using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddIPGBillPaymentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IPGBillPaymentDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceNumber = table.Column<long>(type: "bigint", nullable: true),
                    SeqCounter = table.Column<long>(type: "bigint", nullable: true),
                    MerchantCode = table.Column<long>(type: "bigint", nullable: false),
                    TerminalCode = table.Column<long>(type: "bigint", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ClientEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    AppName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ClientMobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Pin2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Cvv2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ExpireMonth = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ExpireYear = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Track2 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PinBlock = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BillIdentification = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PaymentIdentification = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BatchNumber = table.Column<long>(type: "bigint", nullable: true),
                    IsUndefinedBill = table.Column<bool>(type: "bit", nullable: false),
                    UnqReferenceNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Result = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ShivaCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    SwitchTerminalType = table.Column<long>(type: "bigint", nullable: true),
                    SwitchOriginalTerminalType = table.Column<long>(type: "bigint", nullable: true),
                    EncryptCardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaskedCardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HashedCardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IpgTransactionId = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPGBillPaymentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IPGBillPaymentDetails_IPGTransactions_IpgTransactionId",
                        column: x => x.IpgTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "IPGTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGBillPaymentDetails_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_BaseDateTime",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_EncryptDestinationPAN",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "EncryptCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_HashDestinationPAN",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "HashedCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_RefDateType",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                columns: new[] { "ReferenceNumber", "TransactionDate", "TransactionType" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_ReferenceNumber",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_RequestId",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_ShivaCode",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "ShivaCode");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_TransactionId",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_TransactionType",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPaymentDetails_IpgTransactionId",
                schema: "Transaction",
                table: "IPGBillPaymentDetails",
                column: "IpgTransactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGBillPaymentDetails",
                schema: "Transaction");
        }
    }
}
