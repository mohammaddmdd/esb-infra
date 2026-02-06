using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddPinChargePurchaseTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PinChargePurchaseTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionType = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    RsCode = table.Column<int>(nullable: false),
                    Message = table.Column<string>(maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    RequestId = table.Column<string>(maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(nullable: true),
                    FlowIndex = table.Column<int>(nullable: false),
                    ReferenceId = table.Column<long>(maxLength: 50, nullable: false),
                    NationalCode = table.Column<string>(maxLength: 20, nullable: true),
                    Count = table.Column<int>(maxLength: 10, nullable: false),
                    ProductId = table.Column<int>(maxLength: 10, nullable: false),
                    UserTid = table.Column<string>(maxLength: 50, nullable: true),
                    MobileNumber = table.Column<string>(maxLength: 20, nullable: true),
                    ErrorCode = table.Column<string>(maxLength: 50, nullable: true),
                    EChargeId = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PinChargePurchaseTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PinChargePurchaseTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PinChargeVouchers",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    Pin = table.Column<string>(maxLength: 300, nullable: true),
                    Serial = table.Column<string>(maxLength: 50, nullable: true),
                    PinChargePurchaseTransactionId = table.Column<int>(nullable: true),
                    BaseDateTime = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PinChargeVoucher", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PinChargeVouchers_PinChargePurchaseTransactions_PinChargePurchaseTransactionId",
                        column: x => x.PinChargePurchaseTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "PinChargePurchaseTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_InsertDate",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_IsSuccess",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_ReferenceId",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "ReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_RequestId",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_TransactionId",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_TransactionType",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_UserTid",
                schema: "Transaction",
                table: "PinChargePurchaseTransactions",
                column: "UserTid");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_BaseDateTime",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_InsertDate",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_Pin",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "Pin");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVouchers_PinChargePurchaseTransactionId",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "PinChargePurchaseTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_Serial",
                schema: "Transaction",
                table: "PinChargeVouchers",
                column: "Serial");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PinChargeVouchers",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "PinChargePurchaseTransactions",
                schema: "Transaction");
        }
    }
}
