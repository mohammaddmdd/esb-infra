using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddScoreUsageTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScoreUsageTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FromDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ToDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FileNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ErrorCode = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_ScoreUsageTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScoreUsageTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_BaseDateTime",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_CreateDateTime",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_InsertDate",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_IsSuccess",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_RequestId",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_RsCode",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_TransactionId",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_TransactionType",
                schema: "Transaction",
                table: "ScoreUsageTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScoreUsageTransactions",
                schema: "Transaction");
        }
    }
}
