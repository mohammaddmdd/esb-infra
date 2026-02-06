using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class AddTrackingCodeToDepositChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TRACKINGCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NUMBER(19)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IPGINSTALLMENTPAYMENTDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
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
                    INSTALLATIONNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "DECIMAL(18, 2)", nullable: false),
                    PIN2 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CVV2 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    EXPIREMONTH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    EXPIREYEAR = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    UNQREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    RESULT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESTCARDHOLDERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESTCARDHOLDERFAMILY = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    REMAININGAMOUNT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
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
                    table.PrimaryKey("PK_IPGINSTALLMENTPAYMENTDETAILS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGINSTALLMENTPAYMENTDETAILS_IPGTRANSACTIONS_IPGTRANSACTIONID",
                        column: x => x.IPGTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "IPGTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGINSTALLMENTPAYMENTDETAILS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_TrackingCode",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "TRACKINGCODE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_EncryptDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "ENCRYPTCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_HashDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "HASHEDCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_RefDateType",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_RequestId",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_ShivaCode",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "SHIVACODE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_TransactionId",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGInstallmentPayment_TransactionType",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGINSTALLMENTPAYMENTDETAILS_IPGTRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                column: "IPGTRANSACTIONID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGINSTALLMENTPAYMENTDETAILS",
                schema: "TRANSACTION");

            migrationBuilder.DropIndex(
                name: "IX_DepositStateChangesTransaction_TrackingCode",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION");

            migrationBuilder.DropColumn(
                name: "TRACKINGCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION");
        }
    }
}
