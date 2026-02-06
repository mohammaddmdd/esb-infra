using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddCommissionTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CommissionTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentitemType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DocumentitemValue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CommissionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiveOrReverse = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DocumentNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_CommissionTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommissionTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_BaseDateTime",
                schema: "Transaction",
                table: "CommissionTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_InsertDate",
                schema: "Transaction",
                table: "CommissionTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_IsSuccess",
                schema: "Transaction",
                table: "CommissionTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_RequestId",
                schema: "Transaction",
                table: "CommissionTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_TransactionId",
                schema: "Transaction",
                table: "CommissionTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_TransactionType",
                schema: "Transaction",
                table: "CommissionTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommissionTransactions",
                schema: "Transaction");

        }
    }
}
