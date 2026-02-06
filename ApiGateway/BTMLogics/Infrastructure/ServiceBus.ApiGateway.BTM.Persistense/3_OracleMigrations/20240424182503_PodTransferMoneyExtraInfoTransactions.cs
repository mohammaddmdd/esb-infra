using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class PodTransferMoneyExtraInfoTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COUNT",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "CURRENCYCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "EXTRAINFO",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "OTT",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PROFILEFIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PROFILEJOINDATE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PROFILELASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PROFILENICKNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PROFILESSOID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PROFILEUSERNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "USERNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "USERSSOID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "USERSSOISSUERCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "WALLET",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "WALLETCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.CreateTable(
                name: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    TRANSACTIONTYPE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    SOURCEIBAN = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    DESTINATIONIBAN = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    RECEIVERFULLNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    DOCUMENTITEMRELATEBRANCHCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    DOCUMENTITEMRELATEBRANCHNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    FIRSTNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    LASTNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SENDERFULLNAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    DETAILTYPEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DETAILTYPE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SENDERFIRSTNAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    SENDERLASTNAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    PAYMENTBILLNUMBER = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: true),
                    ISCASH = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    REQUESTNATIONALCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    PODTRANSFERMONEYTRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PodTransferMoneyExtraInfo", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PODTRANSFERMONEYEXTRAINFOTRANSACTIONS_PODTRANSFERMONEYTRANSACTRIONS_PODTRANSFERMONEYTRANSACTIONID",
                        column: x => x.PODTRANSFERMONEYTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "PODTRANSFERMONEYTRANSACTRIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_BaseDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_DetailType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "DETAILTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_InsertDate",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_PodTransferMoneyTransactionId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "PODTRANSFERMONEYTRANSACTIONID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_SourceIban",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                column: "SOURCEIBAN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.AddColumn<int>(
                name: "COUNT",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CURRENCYCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EXTRAINFO",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NCLOB",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OTT",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PROFILEFIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PROFILEJOINDATE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PROFILELASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PROFILENICKNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PROFILESSOID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PROFILEUSERNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "USERNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "USERSSOID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "USERSSOISSUERCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NUMBER(19)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WALLET",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WALLETCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);
        }
    }
}
