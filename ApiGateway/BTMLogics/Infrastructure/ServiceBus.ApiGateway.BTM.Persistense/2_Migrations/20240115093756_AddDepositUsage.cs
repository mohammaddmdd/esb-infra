using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddDepositUsage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DepositUsageTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FileNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UsedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RemainingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UsedAverageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReturnTerm = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    StandardRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ScoreStorageType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RemainingWithRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositUsageTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositUsageTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_BaseDateTime",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_CreateDateTime",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_DepositNumber",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "DepositNumber");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_FileNumber",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "FileNumber");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_InsertDate",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_IsSuccess",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_RequestId",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_RsCode",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_TransactionCode",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "TransactionCode");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_TransactionId",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_TransactionType",
                schema: "Transaction",
                table: "DepositUsageTransactions",
                column: "TransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DepositUsageTransactions",
                schema: "Transaction");
        }
    }
}
