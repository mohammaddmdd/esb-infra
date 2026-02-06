using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class CyberCardTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CyberCardTransaction",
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
                    ReferenceNumber = table.Column<string>(maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CyberCardTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CyberCardTransaction_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_BaseDateTime",
                schema: "Transaction",
                table: "CyberCardTransaction",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_InsertDate",
                schema: "Transaction",
                table: "CyberCardTransaction",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_IsSuccess",
                schema: "Transaction",
                table: "CyberCardTransaction",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_RequestId",
                schema: "Transaction",
                table: "CyberCardTransaction",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_TransactionId",
                schema: "Transaction",
                table: "CyberCardTransaction",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_TransactionType",
                schema: "Transaction",
                table: "CyberCardTransaction",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CyberCardTransaction",
                schema: "Transaction");

        }
    }
}
