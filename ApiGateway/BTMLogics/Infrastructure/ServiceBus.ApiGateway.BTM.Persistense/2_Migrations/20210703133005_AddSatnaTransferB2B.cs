using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddSatnaTransferB2B : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SatnaB2BTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MoneySourceAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DestBankCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransactionNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: false),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SatnaB2BTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SatnaB2BTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CSatnaB2BTransactions_InsertDate",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_BaseDateTime",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_IsSuccess",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_RequestId",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_TransactionId",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_TransactionType",
                schema: "Transaction",
                table: "SatnaB2BTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SatnaB2BTransactions",
                schema: "Transaction");
        }
    }
}
