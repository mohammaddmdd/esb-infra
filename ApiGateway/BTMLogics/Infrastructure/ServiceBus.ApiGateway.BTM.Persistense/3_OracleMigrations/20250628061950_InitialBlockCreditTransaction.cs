using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class InitialBlockCreditTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.CreateTable(
                name: "BLOCKCREDITTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    HASHCODE = table.Column<string>(type: "VARCHAR2(500)", maxLength: 500, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    WALLET = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true),
                    PAYMENTTERMINALTYPE = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true),
                    GROUPTYPE = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true),
                    UNIQUEID = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    BLOCKENDDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CREATIONDATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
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
                    table.PrimaryKey("PK_BLOCKCREDITTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BLOCKCREDITTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_HashCode",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "HASHCODE");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_RequestId",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_RsCode",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BLOCKCREDITTRANSACTIONS",
                schema: "TRANSACTION");

        }
    }
}
