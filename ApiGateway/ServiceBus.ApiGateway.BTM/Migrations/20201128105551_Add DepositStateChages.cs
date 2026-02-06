using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddDepositStateChages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AhkamBlockDepositTransactions",
                schema: "Transaction");

            migrationBuilder.CreateTable(
                name: "DepositStateChangesTransaction",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionType = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    RsCode = table.Column<int>(nullable: false),
                    Message = table.Column<string>(maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    RequestId = table.Column<string>(maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(nullable: true),
                    FlowIndex = table.Column<int>(nullable: false),
                    Organization = table.Column<int>(nullable: false),
                    LetterNumber = table.Column<string>(maxLength: 500, nullable: true),
                    PersonType = table.Column<int>(nullable: false),
                    PersonCode = table.Column<string>(maxLength: 50, nullable: true),
                    BlockAmount = table.Column<long>(nullable: false),
                    BlockedAmount = table.Column<long>(nullable: false),
                    AccountNumber = table.Column<string>(maxLength: 50, nullable: true),
                    DueDate = table.Column<string>(maxLength: 30, nullable: true),
                    ErrorCode = table.Column<string>(maxLength: 50, nullable: true),
                    TransactionCode = table.Column<string>(maxLength: 500, nullable: true),
                    BlockLetterNumber = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositStateChangesTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositStateChangesTransaction_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_BaseDateTime",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_InsertDate",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_IsSuccess",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_RequestId",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_TransactionId",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_TransactionType",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DepositStateChangesTransaction",
                schema: "Transaction");

            migrationBuilder.CreateTable(
                name: "AhkamBlockDepositTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BlockAmount = table.Column<long>(type: "bigint", nullable: false),
                    BlockedAmount = table.Column<long>(type: "bigint", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    LetterNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Organization = table.Column<int>(type: "int", nullable: false),
                    PersonCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PersonType = table.Column<int>(type: "int", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestZone = table.Column<int>(type: "int", nullable: false),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    TransactionType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AhkamBlockDepositTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AhkamBlockDepositTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AhkamBlockDepositTransaction_BaseDateTime",
                schema: "Transaction",
                table: "AhkamBlockDepositTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_AhkamBlockDepositTransaction_InsertDate",
                schema: "Transaction",
                table: "AhkamBlockDepositTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_AhkamBlockDepositTransaction_IsSuccess",
                schema: "Transaction",
                table: "AhkamBlockDepositTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_AhkamBlockDepositTransaction_RequestId",
                schema: "Transaction",
                table: "AhkamBlockDepositTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AhkamBlockDepositTransaction_TransactionId",
                schema: "Transaction",
                table: "AhkamBlockDepositTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_AhkamBlockDepositTransaction_TransactionType",
                schema: "Transaction",
                table: "AhkamBlockDepositTransactions",
                column: "TransactionType");
        }
    }
}
