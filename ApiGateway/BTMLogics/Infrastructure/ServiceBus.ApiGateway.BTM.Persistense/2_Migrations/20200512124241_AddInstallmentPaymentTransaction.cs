using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddInstallmentPaymentTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallmentPaymentTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    Amount = table.Column<long>(nullable: false),
                    SourceAccount = table.Column<string>(nullable: true),
                    TransactionId = table.Column<string>(nullable: true),
                    TransactionCode = table.Column<string>(nullable: true),
                    EffectiveDate = table.Column<string>(nullable: true),
                    FileNumber = table.Column<string>(nullable: true),
                    Type = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    ErrorCode = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    RsCode = table.Column<int>(nullable: false),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallmentPaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallmentPaymentTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransactions_TransactionId",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallmentPaymentTransactions",
                schema: "Transaction");
        }
    }
}
