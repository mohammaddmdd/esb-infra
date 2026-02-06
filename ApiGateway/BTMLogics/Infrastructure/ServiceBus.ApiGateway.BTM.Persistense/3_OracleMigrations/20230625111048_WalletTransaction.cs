using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class WalletTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WALLETTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    REQUESTNO = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    HOSTKEY = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    WALLETACCOUNTNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TARGETWALLETACCOUNTNO = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WALLETTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_WALLETTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_Amount",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "AMOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_HostKey",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "HOSTKEY");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_RequestId",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_RequestNo",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "REQUESTNO");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_RsCode",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_TargetWalletAccountNo",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "TARGETWALLETACCOUNTNO");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransaction_WalletAccountNumber",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                column: "WALLETACCOUNTNUMBER");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WALLETTRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
