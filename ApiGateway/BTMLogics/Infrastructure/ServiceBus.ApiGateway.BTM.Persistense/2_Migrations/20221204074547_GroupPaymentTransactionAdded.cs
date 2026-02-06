using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class GroupPaymentTransactionAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupPaymentTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LineCount = table.Column<long>(type: "bigint", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalCommissionACHAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalCommissionSatnaAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsValidChecksum = table.Column<bool>(type: "bit", nullable: true),
                    ProgressState = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    SourceDeposit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RefundDeposit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DiscountPercent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SourceDepositCommission = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Checksum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DestinationFilePath = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: true),
                    SourceFilePath = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    ErrorFileSize = table.Column<long>(type: "bigint", nullable: true),
                    CallBackUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_GroupPaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupPaymentTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_BaseDateTime",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_InsertDate",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_IsSuccess",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_RequestId",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_TransactionId",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_TransactionType",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupPaymentTransactions",
                schema: "Transaction");
        }
    }
}
