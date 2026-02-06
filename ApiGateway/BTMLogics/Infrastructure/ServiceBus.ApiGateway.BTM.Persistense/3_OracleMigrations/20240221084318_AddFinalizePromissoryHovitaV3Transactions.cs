using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddFinalizePromissoryHovitaV3Transactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {            
            migrationBuilder.CreateTable(
                name: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    SAFTEHREQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SIGNEDPDF = table.Column<string>(type: "NCLOB", nullable: true),
                    UNSIGNEDPDF = table.Column<string>(type: "NCLOB", nullable: true),
                    PAYMENTID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    CLIENTINFO = table.Column<string>(type: "NCLOB", nullable: true),
                    PROMISSORYID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MULTISIGNEDPDF = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_FINALIZEPROMISSORYHOVITAV3TRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FINALIZEPROMISSORYHOVITAV3TRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_InsertDate",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_IsSuccess",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_PaymentId",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "PAYMENTID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_PromissoryId",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "PROMISSORYID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_RequestId",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_RsCode",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_SaftehRequestId",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "SAFTEHREQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_TransactionId",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryHovitaV3Transaction_TransactionType",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                schema: "TRANSACTION");           
        }
    }
}
