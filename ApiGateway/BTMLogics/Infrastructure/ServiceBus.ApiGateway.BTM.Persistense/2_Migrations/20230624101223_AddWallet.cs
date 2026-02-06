using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddWallet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.CreateTable(
                name: "WalletTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HostKey = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    WalletAccountNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TargetWalletAccountNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_WalletTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_Amount",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "Amount");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_BaseDateTime",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_CreateDateTime",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_HostKey",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "HostKey");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_InsertDate",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_IsSuccess",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_RequestId",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_RequestNo",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "RequestNo");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_RsCode",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_TargetWalletAccountNo",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "TargetWalletAccountNo");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_TransactionId",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_TransactionType",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_WalletAccountNumber",
                schema: "Transaction",
                table: "WalletTransactions",
                column: "WalletAccountNumber");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WalletTransactions",
                schema: "Transaction");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
