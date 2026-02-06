using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class IPGTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IPGTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    REFERENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    SEQCOUNTER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    MTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TERMID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    MERCHANTCODE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    UNQREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MASKEDCARDNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    HASHEDCARDNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_IPGTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IPGCARDINFODETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    REFERENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SWITCHTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SWITCHORIGINALTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    APPNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ENCRYPTDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MASKDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    HASHDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PHONENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    USERAGENT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DEVICEID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PLATFORM = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    IPGTRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPGCARDINFODETAILS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGCARDINFODETAILS_IPGTRANSACTIONS_IPGTRANSACTIONID",
                        column: x => x.IPGTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "IPGTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGCARDINFODETAILS_IPGTRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "IPGTRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_EncryptDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "ENCRYPTDESTINATIONPAN");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_HashDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "HASHDESTINATIONPAN");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_RefDateType",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_RequestId",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_EncryptCardNumber",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "ENCRYPTCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_HashedCardNumber",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "HASHEDCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_MerchantCode",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "MERCHANTCODE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_MTerminalType",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "MTERMINALTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_RefDateType",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_RequestId",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_RsCode",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_TermId",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "TERMID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransaction_UnqReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                column: "UNQREFERENCENUMBER");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGCARDINFODETAILS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "IPGTRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
