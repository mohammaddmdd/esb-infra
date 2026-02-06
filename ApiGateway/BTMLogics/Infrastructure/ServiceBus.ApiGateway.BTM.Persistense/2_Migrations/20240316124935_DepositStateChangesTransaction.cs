using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class DepositStateChangesTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DepositStateChangesPhoenixTransactions",
                schema: "Transaction");

            migrationBuilder.AddColumn<string>(
                name: "DepositTraceNumber",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Password",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceNumber",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WithdrawTraceNumber",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepositTraceNumber",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "Password",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "TraceNumber",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "WithdrawTraceNumber",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.CreateTable(
                name: "DepositStateChangesPhoenixTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BlockTypeCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DepositTraceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    DueDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false),
                    Iban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    LetterCauseCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LetterContext = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    LetterContextImage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LetterDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LetterDeadline = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LetterNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LetterReceiptDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LetterTitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    OrganizationCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Port = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RelatedLetterNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    SwiftCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    TraceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    WithdrawTraceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositStateChangesPhoenixTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositStateChangesPhoenixTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_BaseDateTime",
                schema: "Transaction",
                table: "DepositStateChangesPhoenixTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_InsertDate",
                schema: "Transaction",
                table: "DepositStateChangesPhoenixTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_IsSuccess",
                schema: "Transaction",
                table: "DepositStateChangesPhoenixTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_RequestId",
                schema: "Transaction",
                table: "DepositStateChangesPhoenixTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_TransactionId",
                schema: "Transaction",
                table: "DepositStateChangesPhoenixTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_TransactionType",
                schema: "Transaction",
                table: "DepositStateChangesPhoenixTransactions",
                column: "TransactionType");
        }
    }
}
