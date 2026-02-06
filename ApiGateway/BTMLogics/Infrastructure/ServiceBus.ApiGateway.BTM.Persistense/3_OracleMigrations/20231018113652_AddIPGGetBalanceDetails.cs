using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIPGGetBalanceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.CreateTable(
                name: "IPGGETBALANCEDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    REFERENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SEQCOUNTER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    MERCHANTCODE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    TERMINALCODE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CARDNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CLIENTEMAIL = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    APPNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    RESULT = table.Column<int>(type: "NUMBER(10)", maxLength: 250, nullable: false),
                    CLIENTMOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MASKEDCARDNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    HASHEDCARDNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    UNQREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_IPGGETBALANCEDETAILS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGGETBALANCEDETAILS_IPGTRANSACTIONS_IPGTRANSACTIONID",
                        column: x => x.IPGTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "IPGTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGGETBALANCEDETAILS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_EncryptCardNumber",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "ENCRYPTCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_HashedCardNumber",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "HASHEDCARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_RefDateType",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_RequestId",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_TransactionId",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGetBalance_TransactionType",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGGETBALANCEDETAILS_IPGTRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                column: "IPGTRANSACTIONID");

            migrationBuilder.AddForeignKey(
               name: "FK_IPGGETBALANCEDETAILS_TRANSACTIONS_TRANSACTIONID",
               schema: "TRANSACTION",
               table: "IPGGETBALANCEDETAILS",
               column: "TRANSACTIONID",
               principalSchema: "TRANSACTION",
               principalTable: "TRANSACTIONS",
               principalColumn: "TRANSACTIONID",
               onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPGGETBALANCEDETAILS",
                schema: "TRANSACTION");

        }
    }
}
