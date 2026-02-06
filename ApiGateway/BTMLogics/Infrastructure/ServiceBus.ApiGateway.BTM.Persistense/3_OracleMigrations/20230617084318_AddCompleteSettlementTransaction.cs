using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class AddCompleteSettlementTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "COMPLETESETTLEMENTTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    USERID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SOURCETOOLID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TOOLCODE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESTINATIONTOOLID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SETTLEMENTID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SETTLEMENTSTATUS = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    DONEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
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
                    table.PrimaryKey("PK_COMPLETESETTLEMENTTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_COMPLETESETTLEMENTTRANSACTION_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_DestinationToolId",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "DESTINATIONTOOLID");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_RequestId",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_RsCode",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_SourceToolId",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "SOURCETOOLID");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_UserId",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "USERID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "COMPLETESETTLEMENTTRANSACTION",
                schema: "TRANSACTION");
        }
    }
}
