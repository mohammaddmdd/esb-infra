using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddDepositUsageTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DEPOSITUSAGETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    FROMDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    TODATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    FILENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    USEDAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    BRANCHCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    RATE = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    REMAININGAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    USEDAVERAGEAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    RETURNTERM = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    STANDARDRATE = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    SCORESTORAGETYPE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REMAININGWITHRATE = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_DEPOSITUSAGETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DEPOSITUSAGETRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_DepositNumber",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "DEPOSITNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_FileNumber",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "FILENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_RequestId",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_RsCode",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_TransactionCode",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "TRANSACTIONCODE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositUsageTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DEPOSITUSAGETRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
