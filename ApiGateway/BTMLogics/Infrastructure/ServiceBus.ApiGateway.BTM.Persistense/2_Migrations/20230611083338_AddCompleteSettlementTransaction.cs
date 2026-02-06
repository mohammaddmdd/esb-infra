using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddCompleteSettlementTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompleteSettlementTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SourceToolId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ToolCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DestinationToolId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PaymentId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SettlementId = table.Column<long>(type: "bigint", nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SettlementStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    DoneDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_CompleteSettlementTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompleteSettlementTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_BaseDateTime",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_CreateDateTime",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_DestinationToolId",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "DestinationToolId");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_InsertDate",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_IsSuccess",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_RequestId",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_RsCode",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_SourceToolId",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "SourceToolId");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_TransactionId",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_TransactionType",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_UserId",
                schema: "Transaction",
                table: "CompleteSettlementTransactions",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompleteSettlementTransactions",
                schema: "Transaction");
        }
    }
}
