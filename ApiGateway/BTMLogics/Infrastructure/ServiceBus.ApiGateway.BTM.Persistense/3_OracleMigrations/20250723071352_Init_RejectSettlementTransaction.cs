using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class Init_RejectSettlementTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
  
            migrationBuilder.CreateTable(
                name: "REJECTSETTLEMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ORIGINALTRANSACTIONID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: true),
                    SETTLEMENTID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    ERRORCODE = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: true),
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
                    table.PrimaryKey("PK_REJECTSETTLEMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_REJECTSETTLEMENTTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_OriginalTransactionId",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "ORIGINALTRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_RequestId",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_RsCode",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_RejectSettlementTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "REJECTSETTLEMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "REJECTSETTLEMENTTRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
