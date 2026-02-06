using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddTopUpTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TopUpTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    RefillTransactionId = table.Column<string>(nullable: true),
                    Amount = table.Column<string>(nullable: true),
                    MobileNumber = table.Column<string>(nullable: true),
                    TransactionDate = table.Column<string>(nullable: true),
                    ChargeType = table.Column<string>(nullable: true),
                    TerminalType = table.Column<string>(nullable: true),
                    TerminalName = table.Column<string>(nullable: true),
                    RsCode = table.Column<int>(nullable: false),
                    IsSuccess = table.Column<bool>(nullable: false),
                    ErrorCode = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopUpTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TopUpTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransactions_TransactionId",
                schema: "Transaction",
                table: "TopUpTransactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TopUpTransactions",
                schema: "Transaction");
        }
    }
}
