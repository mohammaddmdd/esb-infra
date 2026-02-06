using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class PayaSatnaAsyncTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayaSatnaAsyncTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    SourceDepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiverFullName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DestinationIBAN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransactionDate = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    IsAutoVerify = table.Column<bool>(type: "bit", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransactionBillNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NationalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Amount = table.Column<long>(type: "bigint", maxLength: 50, nullable: false),
                    EndToEndId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_PayaSatnaAsyncTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PayaSatnaAsyncTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_DestinationIBAN",
                schema: "Transaction",
                table: "PayaSatnaAsyncTransactions",
                column: "DestinationIBAN",
                filter: "[DestinationIBAN] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_InsertDate",
                schema: "Transaction",
                table: "PayaSatnaAsyncTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_IsSuccess",
                schema: "Transaction",
                table: "PayaSatnaAsyncTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_RequestId",
                schema: "Transaction",
                table: "PayaSatnaAsyncTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_TransactionId",
                schema: "Transaction",
                table: "PayaSatnaAsyncTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_TransactionType",
                schema: "Transaction",
                table: "PayaSatnaAsyncTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayaSatnaAsyncTransactions",
                schema: "Transaction");
        }
    }
}
