using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddDepositWithoutAmountPhoenixTransactionsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DepositWithoutAmountPhoenixTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SwiftCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    OrganizationCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SubSystem = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BlockTypeCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LetterNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LetterTitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LetterContext = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    LetterCauseCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LetterDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LetterReceiptDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LetterDeadline = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LetterContextImage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TraceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_DepositWithoutAmountPhoenixTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositWithoutAmountPhoenixTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_BaseDateTime",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_InsertDate",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_IsSuccess",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_RequestId",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_TransactionId",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_TransactionType",
                schema: "Transaction",
                table: "DepositWithoutAmountPhoenixTransactions",
                column: "TransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DepositWithoutAmountPhoenixTransactions",
                schema: "Transaction");
        }
    }
}
