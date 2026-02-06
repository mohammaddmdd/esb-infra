using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class ArdTransactionAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArdTransaction",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferResult = table.Column<short>(nullable: false),
                    SourceAccountNumber = table.Column<string>(nullable: true),
                    DocNumber = table.Column<string>(nullable: true),
                    TotalAmount = table.Column<long>(nullable: false),
                    PaymentId = table.Column<string>(nullable: true),
                    SecondPaymentId = table.Column<string>(nullable: true),
                    DestinationTransferInfoList = table.Column<string>(nullable: true),
                    EscrowAccountNumber = table.Column<string>(nullable: true),
                    SecondDocNumber = table.Column<string>(nullable: true),
                    TransactionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArdTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArdTransaction_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_TransactionId",
                schema: "Transaction",
                table: "ArdTransaction",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArdTransaction",
                schema: "Transaction");
        }
    }
}
