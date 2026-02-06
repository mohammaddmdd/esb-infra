using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class PodIssueDocumentTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PODISSUEDOCUMENTTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SOURCEDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    WORKINGDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    TRANSACTIONTYPECODES = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MERCHANTBANKID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TERMINAL = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BRANCHCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    SOURCEDOCUMENTITEMDESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    DESTINATIONDOCUMENTITEMDESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    LOCALTRANSACTIONDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    LOCALTRANSACTIONTIME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CARDNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTINATIONDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    ISSUANCEDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CURRENCYCODE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    TRANSACTIONNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PODISSUEDOCUMENTTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PODISSUEDOCUMENTTRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_BaseDateTime",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_CreateDateTime",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_DestinationDepositNumber",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "DESTINATIONDEPOSITNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_InsertDate",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_ReferenceNumber",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_RequestId",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_RsCode",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_SourceDepositNumber",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "SOURCEDEPOSITNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_TransactionId",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PodIssueDocumentConfiguration_TransactionType",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                column: "TRANSACTIONTYPE");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PODISSUEDOCUMENTTRANSACTION",
                schema: "TRANSACTION");
        }
    }
}
