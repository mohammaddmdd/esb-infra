using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class InitPodSettlementIssueDocumentTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    USERID = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    SOURCETOOLID = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TOOLCODE = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    DESTINATIONTOOLID = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    PAYMENTID = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    ORIGINALTRANSACTIONID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: true),
                    ENDTOENDID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: true),
                    DETAILTYPE = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    PODSETTLEMENTTYPE = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
                    TOKEN = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    GUILDCODE = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    SETTLEMENTID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true),
                    SETTLEMENTSTATUS = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    DONEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    INSERTTYPE = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_PODSETTLEMENTISSUEDOCTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PODSETTLEMENTISSUEDOCTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_DestinationToolId",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "DESTINATIONTOOLID");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_InsertType",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "INSERTTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_PodSettlementType",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "PODSETTLEMENTTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_RsCode",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_SourceToolId",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "SOURCETOOLID");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PodSettlementIssueDocTransaction_UserId",
                schema: "TRANSACTION",
                table: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                column: "USERID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PODSETTLEMENTISSUEDOCTRANSACTIONS",
                schema: "TRANSACTION");

        }
    }
}
