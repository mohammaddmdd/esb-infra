using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class PodIssueDocumentTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PodIssueDocumentTransaction",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceDepositNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkingDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TransactionTypeCodes = table.Column<int>(type: "int", nullable: false),
                    MerchantBankId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Terminal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BranchCode = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SourceDocumentItemDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DestinationDocumentItemDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LocalTransactionDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LocalTransactionTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DestinationDepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IssuanceDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CurrencyCode = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    TransactionNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PodIssueDocumentTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PodIssueDocumentTransaction_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_BaseDateTime",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_CreateDateTime",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_DestinationDepositNumber",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "DestinationDepositNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_InsertDate",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_ReferenceNumber",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_RequestId",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_RsCode",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_SourceDepositNumber",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "SourceDepositNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_TransactionId",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_TransactionType",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PodIssueDocumentTransaction",
                schema: "Transaction");
        }
    }
}
