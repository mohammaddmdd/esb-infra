using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class Init_RejectSettlementTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RejectSettlementTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OriginalTransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    SettlementId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RejectSettlementTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RejectSettlementTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_BaseDateTime",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_CreateDateTime",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_InsertDate",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_IsSuccess",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_OriginalTransactionId",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "OriginalTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_RequestId",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_RsCode",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_TransactionId",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_TransactionType",
                schema: "Transaction",
                table: "RejectSettlementTransactions",
                column: "TransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RejectSettlementTransactions",
                schema: "Transaction");
        }
    }
}
