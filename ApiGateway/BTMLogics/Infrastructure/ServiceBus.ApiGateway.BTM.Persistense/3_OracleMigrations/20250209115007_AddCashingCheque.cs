using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddCashingCheque : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CASHINGCHEQUETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ERRORCODE = table.Column<string>(type: "VARCHAR2(4000)", maxLength: 4000, nullable: true),
                    SAYADID = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    HOLDERIBAN = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    DUEDATE = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    AMOUNT = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    METADATA = table.Column<string>(type: "VARCHAR2(4000)", maxLength: 4000, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "VARCHAR2(25)", maxLength: 25, nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "VARCHAR2(4000)", maxLength: 4000, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "VARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CASHINGCHEQUETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CASHINGCHEQUETRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_HolderIban",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "HOLDERIBAN");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_RsCode",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_SayadId",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "SAYADID");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CashingChequeTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CASHINGCHEQUETRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
