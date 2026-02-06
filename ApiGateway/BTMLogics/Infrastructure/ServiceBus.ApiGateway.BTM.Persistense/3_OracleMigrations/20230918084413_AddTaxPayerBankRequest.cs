using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddTaxPayerBankRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TAXPAYERBANKREQUESTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    BATCHSIZE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    NOTIFICATIONDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    DUEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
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
                    table.PrimaryKey("PK_TAXPAYERBANKREQUESTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TAXPAYERBANKREQUESTTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateTable(
                name: "TAXPAYERBANKREQUESTDETAIL",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IDENTITYNUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    FROMDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    TODATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    NATIONALID = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    NAMEFAMILY = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PERSONTYPE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    TAXPAYERBANKREQUESTID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAXPAYERBANKREQUESTDETAIL", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TAXPAYERBANKREQUESTDETAIL_TAXPAYERBANKREQUESTTRANSACTION_TAXPAYERBANKREQUESTID",
                        column: x => x.TAXPAYERBANKREQUESTID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TAXPAYERBANKREQUESTTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_FromDate",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                column: "FROMDATE");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_NameFamily",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                column: "NAMEFAMILY");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_NationalId",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                column: "NATIONALID");

            migrationBuilder.CreateIndex(
                name: "IX_TAXPAYERBANKREQUESTDETAIL_TAXPAYERBANKREQUESTID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                column: "TAXPAYERBANKREQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestDetail_ToDate",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                column: "TODATE");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_RequestId",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_RsCode",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_TaxPayerBankRequestTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TAXPAYERBANKREQUESTDETAIL",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "TAXPAYERBANKREQUESTTRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
