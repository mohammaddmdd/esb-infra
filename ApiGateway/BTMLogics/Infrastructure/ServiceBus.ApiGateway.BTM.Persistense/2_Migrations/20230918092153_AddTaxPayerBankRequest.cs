using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddTaxPayerBankRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaxPayerBankRequestTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchSize = table.Column<long>(type: "bigint", nullable: true),
                    NotificationDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DueDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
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
                    table.PrimaryKey("PK_TaxPayerBankRequestTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxPayerBankRequestTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateTable(
                name: "TaxPayerBankRequestDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdentityNumber = table.Column<long>(type: "bigint", nullable: true),
                    FromDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ToDate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NameFamily = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PersonType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    TaxPayerBankRequestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxPayerBankRequestDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxPayerBankRequestDetails_TaxPayerBankRequestTransactions_TaxPayerBankRequestId",
                        column: x => x.TaxPayerBankRequestId,
                        principalSchema: "Transaction",
                        principalTable: "TaxPayerBankRequestTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_FromDate",
                schema: "Transaction",
                table: "TaxPayerBankRequestDetails",
                column: "FromDate");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_NameFamily",
                schema: "Transaction",
                table: "TaxPayerBankRequestDetails",
                column: "NameFamily");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_NationalId",
                schema: "Transaction",
                table: "TaxPayerBankRequestDetails",
                column: "NationalId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_ToDate",
                schema: "Transaction",
                table: "TaxPayerBankRequestDetails",
                column: "ToDate");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetails_TaxPayerBankRequestId",
                schema: "Transaction",
                table: "TaxPayerBankRequestDetails",
                column: "TaxPayerBankRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_BaseDateTime",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_CreateDateTime",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_InsertDate",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_IsSuccess",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_RequestId",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_RsCode",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_TransactionId",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_TransactionType",
                schema: "Transaction",
                table: "TaxPayerBankRequestTransactions",
                column: "TransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaxPayerBankRequestDetails",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "TaxPayerBankRequestTransactions",
                schema: "Transaction");
        }
    }
}
