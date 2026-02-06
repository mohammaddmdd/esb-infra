using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddGetBalanceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IPGGetBalanceDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceNumber = table.Column<long>(type: "bigint", nullable: true),
                    SeqCounter = table.Column<long>(type: "bigint", nullable: true),
                    MerchantCode = table.Column<long>(type: "bigint", nullable: false),
                    TerminalCode = table.Column<long>(type: "bigint", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CardNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ClientEmail = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AppName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Result = table.Column<int>(type: "int", maxLength: 250, nullable: false),
                    ClientMobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EncryptCardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaskedCardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HashedCardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UnqReferenceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IpgTransactionId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_IPGGetBalanceDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IPGGetBalanceDetails_IPGTransactions_IpgTransactionId",
                        column: x => x.IpgTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "IPGTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGGetBalanceDetails_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_BaseDateTime",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_EncryptDestinationPAN",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "EncryptCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_HashDestinationPAN",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "HashedCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_RefDateType",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                columns: new[] { "ReferenceNumber", "TransactionDate", "TransactionType" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_ReferenceNumber",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_RequestId",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_TransactionId",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_TransactionType",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalanceDetails_IpgTransactionId",
                schema: "Transaction",
                table: "IPGGetBalanceDetails",
                column: "IpgTransactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGGetBalanceDetails",
                schema: "Transaction");
        }
    }
}
