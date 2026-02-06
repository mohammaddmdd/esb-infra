using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class ArdV2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Version",
                schema: "Transaction",
                table: "ArdTransactions",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ArdPaymentInvoiceItems",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: false),
                    Version = table.Column<int>(nullable: false),
                    DestinationAccountNumber = table.Column<string>(nullable: true),
                    DestinationComment = table.Column<string>(nullable: true),
                    Amount = table.Column<long>(nullable: false),
                    EscrowAccountNumber = table.Column<string>(nullable: true),
                    EscrowComment = table.Column<string>(nullable: true),
                    PaymentId = table.Column<string>(nullable: true),
                    InvoiceId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArdPaymentInvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArdPaymentInvoiceItems_ArdPaymentInvoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "dbo",
                        principalTable: "ArdPaymentInvoices",
                        principalColumn: "InvoiceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArdTransactionItems",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    DestinationAccountNumber = table.Column<string>(nullable: true),
                    DestinationComment = table.Column<string>(nullable: true),
                    Amount = table.Column<long>(nullable: false),
                    EscrowAccountNumber = table.Column<string>(nullable: true),
                    EscrowComment = table.Column<string>(nullable: true),
                    PaymentId = table.Column<string>(nullable: true),
                    ArdTransactionId = table.Column<int>(nullable: false),
                    BaseDateTime = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArdTransactionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArdTransactionItems_ArdTransactions_ArdTransactionId",
                        column: x => x.ArdTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "ArdTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoiceItems_InvoiceId",
                schema: "dbo",
                table: "ArdPaymentInvoiceItems",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransactionItems_ArdTransactionId",
                schema: "Transaction",
                table: "ArdTransactionItems",
                column: "ArdTransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArdPaymentInvoiceItems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ArdTransactionItems",
                schema: "Transaction");

            migrationBuilder.DropColumn(
                name: "Version",
                schema: "Transaction",
                table: "ArdTransactions");
        }
    }
}
