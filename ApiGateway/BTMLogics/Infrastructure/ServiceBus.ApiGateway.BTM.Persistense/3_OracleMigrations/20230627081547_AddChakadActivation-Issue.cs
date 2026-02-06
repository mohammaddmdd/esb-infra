using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class AddChakadActivationIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CHAKADACTIVATIONTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    SHAHABID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    IDCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    IDTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CHALLENGECODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ACTIVATIONTICKETID = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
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
                    table.PrimaryKey("PK_CHAKADACTIVATIONTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHAKADACTIVATIONTRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHAKADCHEQUEISSUETRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SAYADID = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SERIALNO = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SERIESNO = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    FROMIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    DUEDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    TOIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BRANCHCODE = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    CHEQUETYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CHEQUEMEDIA = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CURRENCY = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    REASON = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_CHAKADCHEQUEISSUETRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHAKADCHEQUEISSUETRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHAKADCUSTOMERDETAIL",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CUSTOMERTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SHAHABID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    IDCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    IDTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    NAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LEGALSTAMP = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    SERVICENAME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ACTIVATIONID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CHEQUEISSUEID = table.Column<int>(type: "NUMBER(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAKADCUSTOMERDETAIL", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHAKADCUSTOMERDETAIL_CHAKADACTIVATIONTRANSACTION_ACTIVATIONID",
                        column: x => x.ACTIVATIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "CHAKADACTIVATIONTRANSACTION",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CHAKADCUSTOMERDETAIL_CHAKADCHEQUEISSUETRANSACTION_CHEQUEISSUEID",
                        column: x => x.CHEQUEISSUEID,
                        principalSchema: "TRANSACTION",
                        principalTable: "CHAKADCHEQUEISSUETRANSACTION",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_CreateDateTime",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_IdCode",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "IDCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_IdType",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "IDTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_InsertDate",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_IsSuccess",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_MobileNumber",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "MOBILENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_RequestId",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_RsCode",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_ShahabId",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "SHAHABID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_TransactionId",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_TransactionType",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_CreateDateTime",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_FromIban",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "FROMIBAN");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_InsertDate",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_IsSuccess",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_RequestId",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_RsCode",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_SayadId",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "SAYADID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_ToIban",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "TOIBAN");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_TransactionId",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_TransactionType",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CHAKADCUSTOMERDETAIL_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "ACTIVATIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CHAKADCUSTOMERDETAIL_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "CHEQUEISSUEID");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_CustomerType",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "CUSTOMERTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_IdCode",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "IDCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_IdType",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "IDTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_ServiceName",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "SERVICENAME");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_ShahabId",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "SHAHABID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CHAKADCUSTOMERDETAIL",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHAKADACTIVATIONTRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHAKADCHEQUEISSUETRANSACTION",
                schema: "TRANSACTION");
        }
    }
}
