using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class CashInChequeTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CASHINCHEQUETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    DESTINATIONIBAN = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SOURCEIBAN = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SAYADID = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_CASHINCHEQUETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CASHINCHEQUETRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_BaseDateTime",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_DestIban",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "DESTINATIONIBAN");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_ErrorCode",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "ERRORCODE");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_InsertDate",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_IsSuccess",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_RefNumber",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_RequestId",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_SourceIban",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "SOURCEIBAN");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_TransactionId",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_TrxType",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CASHINCHEQUETRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
