using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class DepositStateChangesPhoenix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.CreateTable(
                name: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SWIFTCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    ORGANIZATIONCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    BLOCKTYPECODE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    PASSWORD = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    LETTERNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LETTERTITLE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LETTERCONTEXT = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    LETTERCAUSECODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LETTERDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    LETTERRECEIPTDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    LETTERDEADLINE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    LETTERCONTEXTIMAGE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRACENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PORT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DUEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    WITHDRAWTRACENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DEPOSITTRACENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    RELATEDLETTERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_DEPOSITSTATECHANGESPHOENIXTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DEPOSITSTATECHANGESPHOENIXTRANSACTION_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_RequestId",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesPhoenixTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DEPOSITSTATECHANGESPHOENIXTRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.CreateTable(
                name: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    BLOCKTYPECODE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    DEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DEPOSITTRACENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    DUEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    IBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    LETTERCAUSECODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LETTERCONTEXT = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    LETTERCONTEXTIMAGE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LETTERDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    LETTERDEADLINE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    LETTERNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    LETTERRECEIPTDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    LETTERTITLE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MESSAGE = table.Column<string>(type: "NCLOB", nullable: true),
                    ORGANIZATIONCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    PASSWORD = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    PORT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    RELATEDLETTERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SWIFTCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    TRACENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    WITHDRAWTRACENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_RequestId",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositWithoutAmountPhoenixTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                column: "TRANSACTIONTYPE");
        }
    }
}
