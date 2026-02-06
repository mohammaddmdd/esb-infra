using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class PayaSatnaAsyncTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PAYASATNAASYNCTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    SOURCEDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RECEIVERFULLNAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DESTINATIONIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ISAUTOVERIFY = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONBILLNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    NATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    ENDTOENDID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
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
                    table.PrimaryKey("PK_PAYASATNAASYNCTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PAYASATNAASYNCTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PayaSatnaAsyncTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PAYASATNAASYNCTRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
