using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class FileTransactionAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FileTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    FileUniqueIdentifier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransferMoneyBillNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SenderDepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SenderCustomerNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_BaseDateTime",
                schema: "Transaction",
                table: "FileTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_FileUniqueIdentifier",
                schema: "Transaction",
                table: "FileTransactions",
                column: "FileUniqueIdentifier");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_InsertDate",
                schema: "Transaction",
                table: "FileTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_IsSuccess",
                schema: "Transaction",
                table: "FileTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_RequestId",
                schema: "Transaction",
                table: "FileTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_TransactionCode",
                schema: "Transaction",
                table: "FileTransactions",
                column: "TransactionCode");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_TransactionId",
                schema: "Transaction",
                table: "FileTransactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FileTransactions",
                schema: "Transaction");
        }
    }
}
