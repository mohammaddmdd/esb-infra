using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class CashInChequeTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CashInChequeTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DestinationIban = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SourceIban = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SayadId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_CashInChequeTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashInChequeTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_BaseDateTime",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_DestinationIban",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "DestinationIban");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_ErrorCode",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "ErrorCode");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_InsertDate",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_IsSuccess",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_ReferenceNumber",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_RequestId",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_SourceIban",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "SourceIban");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_TransactionId",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_TransactionType",
                schema: "Transaction",
                table: "CashInChequeTransactions",
                column: "TransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashInChequeTransactions",
                schema: "Transaction");
        }
    }
}
