using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class ChequeWithrawTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChequeWithrawTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    Seri = table.Column<string>(nullable: true),
                    Serial = table.Column<string>(nullable: true),
                    SayadNumber = table.Column<string>(nullable: true),
                    Date = table.Column<string>(nullable: true),
                    Amount = table.Column<decimal>(nullable: false),
                    CarrierName = table.Column<string>(nullable: true),
                    CarrierLastName = table.Column<string>(nullable: true),
                    CarrierPostalCode = table.Column<string>(nullable: true),
                    CurrencySwiftCode = table.Column<string>(nullable: true),
                    CarrierNationalCode = table.Column<string>(nullable: true),
                    CreditorDepositNumber = table.Column<string>(nullable: true),
                    CommittedDepositNumber = table.Column<string>(nullable: true),
                    CarrierNationalityIsoCode = table.Column<string>(nullable: true),
                    DocumentComment = table.Column<string>(nullable: true),
                    TypeOfCreditorCustomer = table.Column<string>(nullable: true),
                    CreditorNationalCode = table.Column<string>(nullable: true),
                    CreditorMobileNumber = table.Column<string>(nullable: true),
                    CreditorPostalCode = table.Column<string>(nullable: true),
                    CarrierAddress = table.Column<string>(nullable: true),
                    CarrierMobileNumber = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionCode = table.Column<string>(nullable: true),
                    RsCode = table.Column<int>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    ErrorCode = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChequeWithrawTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChequeWithrawTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "Index_TransactionCode ",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "TransactionCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransactions_TransactionId",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChequeWithrawTransactions",
                schema: "Transaction");
        }
    }
}
