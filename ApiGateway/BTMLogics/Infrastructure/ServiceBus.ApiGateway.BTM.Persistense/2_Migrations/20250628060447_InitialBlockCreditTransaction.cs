using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class InitialBlockCreditTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlockCreditTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HashCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Wallet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentTerminalType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GroupType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UniqueId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BlockEndDate = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", maxLength: 6, nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlockCreditTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlockCreditTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

     
         
            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_BaseDateTime",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_CreateDateTime",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_HashCode",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "HashCode");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_InsertDate",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_IsSuccess",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_RequestId",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_RsCode",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_TransactionId",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_TransactionType",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "TransactionType");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlockCreditTransactions",
                schema: "Transaction");


        }
    }
}
