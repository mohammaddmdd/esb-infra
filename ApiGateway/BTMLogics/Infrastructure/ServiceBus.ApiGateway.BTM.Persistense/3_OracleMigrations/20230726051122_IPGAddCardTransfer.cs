using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class IPGAddCardTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "TRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "BASEDATETIME",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CREATEDATETIME",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FLOWINDEX",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "INSERTDATE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "ISSUCCESS",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NCLOB",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "REQUESTZONE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RSCODE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "IPGTRANSFERCARDDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    REFERENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    SWITCHTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SWITCHORIGINALTERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    DESCARDNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    MASKDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ENCRYPTDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    HASHDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSFERKIND = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TRANSFERFROMDESC = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    TRANSFERTODESC = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    IPGTRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPGTRANSFERCARDDETAILS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IPGTRANSFERCARDDETAILS_IPGTRANSACTIONS_IPGTRANSACTIONID",
                        column: x => x.IPGTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "IPGTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGTRANSFERCARDDETAILS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_BaseDateTime",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_EncryptDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "ENCRYPTDESTINATIONPAN");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_HashDestinationPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "HASHDESTINATIONPAN");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_RefDateType",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                columns: new[] { "REFERENCENUMBER", "TRANSACTIONDATE", "TRANSACTIONTYPE" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_ReferenceNumber",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_RequestId",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_TransactionId",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_TransactionType",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTRANSFERCARDDETAILS_IPGTRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                column: "IPGTRANSACTIONID");

            migrationBuilder.AddForeignKey(
                name: "FK_IPGCARDINFODETAILS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IPGCARDINFODETAILS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropTable(
                name: "IPGTRANSFERCARDDETAILS",
                schema: "TRANSACTION");

            migrationBuilder.DropColumn(
                name: "CREATEDATETIME",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "FLOWINDEX",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "INSERTDATE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "ISSUCCESS",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "REQUESTZONE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.DropColumn(
                name: "RSCODE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "TIMESTAMP(7)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP",
                oldMaxLength: 6,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "BASEDATETIME",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "TIMESTAMP(7)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP",
                oldMaxLength: 6,
                oldNullable: true);
        }
    }
}
