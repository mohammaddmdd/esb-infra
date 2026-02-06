using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIPGTransferFromCardToAccountDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {           
            migrationBuilder.CreateTable(
                name: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    REFERENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SEQCOUNTER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    MERCHANTCODE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    TERMINALCODE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    CARDNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CLIENTEMAIL = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    APPNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CLIENTMOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "DECIMAL(18, 2)", nullable: false),
                    PIN2 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CVV2 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    EXPIREMONTH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    EXPIREYEAR = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    DESDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TRANSFERFROMDESC = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TRANSFERTODESC = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESDEPOSITNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    UNQREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    RESULT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SHIVACODE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SWITCHTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SWITCHORIGINALTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MASKEDCARDNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    HASHEDCARDNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    IPGTRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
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
                    table.PrimaryKey("PK_IPGTRANSFERFROMCARDTOACCOUNTDETAILS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGTRANSFERFROMCARDTOACCOUNTDETAILS_IPGTRANSACTIONS_IPGTRANSACTIONID",
                        column: x => x.IPGTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "IPGTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGTRANSFERFROMCARDTOACCOUNTDETAILS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_EncryptDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "ENCRYPTCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_HashDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "HASHEDCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_RefDateType",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_RequestId",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_ShivaCode",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "SHIVACODE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_TransactionId",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferFromCardToAccount_TransactionType",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTRANSFERFROMCARDTOACCOUNTDETAILS_IPGTRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                column: "IPGTRANSACTIONID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                schema: "TRANSACTION");            
        }
    }
}
