using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIPGBillPaymentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {                        
            migrationBuilder.CreateTable(
                name: "IPGBILLPAYMENTDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    REFERENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SEQCOUNTER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    MERCHANTCODE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    TERMINALCODE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    CARDNUMBER = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    CLIENTEMAIL = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    APPNAME = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    CLIENTMOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "DECIMAL(18, 2)", nullable: false),
                    PIN2 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CVV2 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    EXPIREMONTH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    EXPIREYEAR = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TRACK2 = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    PINBLOCK = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    BILLIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    PAYMENTIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    BATCHNUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    ISUNDEFINEDBILL = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    UNQREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                    RESULT = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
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
                    table.PrimaryKey("PK_IPGBILLPAYMENTDETAILS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGBILLPAYMENTDETAILS_IPGTRANSACTIONS_IPGTRANSACTIONID",
                        column: x => x.IPGTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "IPGTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGBILLPAYMENTDETAILS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_EncryptDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "ENCRYPTCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_HashDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "HASHEDCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_RefDateType",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_RequestId",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_ShivaCode",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "SHIVACODE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_TransactionId",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBillPayment_TransactionType",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGBILLPAYMENTDETAILS_IPGTRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                column: "IPGTRANSACTIONID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGBILLPAYMENTDETAILS",
                schema: "TRANSACTION");                       
        }
    }
}
