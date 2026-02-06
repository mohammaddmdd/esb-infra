using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class OpeningLongTermDepositTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CARDREALAMOUNT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.CreateTable(
                name: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CUSTOMERNUMBER = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    DEPOSTYPE = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    SOURCEDEPOSIT = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    DESTDEPOSIT = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    AMOUNT = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    PAYATRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    IBAN = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    ENDTOENDID = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "VARCHAR2(200)", maxLength: 200, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "VARCHAR2(25)", maxLength: 25, nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "VARCHAR2(4000)", maxLength: 4000, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "VARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "VARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPENINGLONGTERMDEPOSITTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_OPENINGLONGTERMDEPOSITTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_DepositNumber",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "DEPOSITNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_RequestId",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_RsCode",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningLongTermDepositTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                column: "TRANSACTIONTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CARDREALAMOUNT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");
        }
    }
}
