using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class InitialPodSettlementIssueDocTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PodSettlementIssueDocTransactions",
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
                    OriginalTransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    EndToEndId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    DetailType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PodSettlementType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SettlementId = table.Column<long>(type: "bigint", nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SettlementStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    DoneDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsertType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_PodSettlementIssueDocTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PodSettlementIssueDocTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_CreateDateTime",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_DestinationToolId",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "DestinationToolId");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_InsertDate",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_InsertType",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "InsertType");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_IsSuccess",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_PodSettlementType",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "PodSettlementType");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_RequestId",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_RsCode",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_SourceToolId",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "SourceToolId");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_TransactionId",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_TransactionType",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_UserId",
                schema: "Transaction",
                table: "PodSettlementIssueDocTransactions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PodSettlementIssueDocTransactions",
                schema: "Transaction");
        }
    }
}
