using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddPolPaymentTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PolPaymentOrderTransactions",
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
                    ErrorCode = table.Column<string>(maxLength: 50, nullable: true),
                    Identifier = table.Column<string>(maxLength: 500, nullable: true),
                    IdentifierType = table.Column<int>(nullable: true),
                    CustomerNumber = table.Column<string>(maxLength: 50, nullable: true),
                    Amount = table.Column<double>(nullable: true),
                    DestIBAN = table.Column<string>(maxLength: 50, nullable: true),
                    TerminalType = table.Column<int>(nullable: true),
                    Description = table.Column<string>(maxLength: 4000, nullable: true),
                    ReferenceNumber = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolPaymentOrderTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PolPaymentOrderTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_CreateDateTime",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_InsertDate",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_IsSuccess",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_RequestId",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_TransactionId",
                schema: "Transaction",
                table: "PolPaymentOrderTransactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolPaymentOrderTransactions",
                schema: "Transaction");
        }
    }
}
