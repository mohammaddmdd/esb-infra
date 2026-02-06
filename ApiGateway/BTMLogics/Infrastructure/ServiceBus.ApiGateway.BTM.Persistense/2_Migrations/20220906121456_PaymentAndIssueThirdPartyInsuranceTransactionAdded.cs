using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class PaymentAndIssueThirdPartyInsuranceTransactionAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.CreateTable(
                name: "PaymentAndIssueThirdPartyInsuranceTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DestCommandID = table.Column<int>(type: "int", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BillIdentificationArg = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PaymentIdentificationArg = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Terminal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", maxLength: 50, nullable: false),
                    SeqNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RefrenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransDate = table.Column<DateTime>(type: "datetime2", maxLength: 20, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentAndIssueThirdPartyInsuranceTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentAndIssueThirdPartyInsuranceTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_BaseDateTime",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_InsertDate",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_IsSuccess",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_RequestId",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_TransactionId",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_TransactionType",
                schema: "Transaction",
                table: "PaymentAndIssueThirdPartyInsuranceTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaymentAndIssueThirdPartyInsuranceTransactions",
                schema: "Transaction");

        }
    }
}
