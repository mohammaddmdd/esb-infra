using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddIPGTransferFromCardToAccountDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IPGTransferFromCardToAccountDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceNumber = table.Column<long>(type: "bigint", nullable: true),
                    SeqCounter = table.Column<long>(type: "bigint", nullable: true),
                    MerchantCode = table.Column<long>(type: "bigint", nullable: false),
                    TerminalCode = table.Column<long>(type: "bigint", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClientIP = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ClientEmail = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AppName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ClientMobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Pin2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Cvv2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ExpireMonth = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ExpireYear = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DesDepositNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TransferFromDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TransferToDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DesDepositName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UnqReferenceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Result = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ShivaCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SwitchTerminalType = table.Column<long>(type: "bigint", nullable: true),
                    SwitchOriginalTerminalType = table.Column<long>(type: "bigint", nullable: true),
                    EncryptCardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaskedCardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HashedCardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_IPGTransferFromCardToAccountDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IPGTransferFromCardToAccountDetails_IPGTransactions_IpgTransactionId",
                        column: x => x.IpgTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "IPGTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGTransferFromCardToAccountDetails_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_BaseDateTime",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_EncryptDestinationPAN",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "EncryptCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_HashDestinationPAN",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "HashedCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_RefDateType",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                columns: new[] { "ReferenceNumber", "TransactionDate", "TransactionType" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_ReferenceNumber",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_RequestId",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_ShivaCode",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "ShivaCode");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_TransactionId",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_TransactionType",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccountDetails_IpgTransactionId",
                schema: "Transaction",
                table: "IPGTransferFromCardToAccountDetails",
                column: "IpgTransactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGTransferFromCardToAccountDetails",
                schema: "Transaction");
        }
    }
}
