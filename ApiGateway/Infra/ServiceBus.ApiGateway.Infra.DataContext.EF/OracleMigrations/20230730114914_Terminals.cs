using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    public partial class Terminals : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TERMINALS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    TERMID = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    MERCHID = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    PUBLICKEY = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    EXPONENT = table.Column<string>(type: "NVARCHAR2(1024)", maxLength: 1024, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    ALLOWEDMULTIPAYMENT = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    TWOSTEP = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    TIMEOUT = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValue: 0),
                    ALLOWEDBILLPAYMENT = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    TERMINALTYPE = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "59"),
                    WEBSITEURL = table.Column<string>(type: "NCLOB", nullable: true),
                    SMALLLOGO = table.Column<string>(type: "NCLOB", nullable: true),
                    LARGELOGO = table.Column<string>(type: "NCLOB", nullable: true),
                    CHANNELTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ALLOWEDSHAPARAKPAYMENT = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    CHECKDOMAIN = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    MULTIPAYMENTTRANSFERTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "0"),
                    VALIDACCOUNTLIST = table.Column<string>(type: "NCLOB", nullable: true),
                    BANKCOMMISSION = table.Column<decimal>(type: "Number(18,2)", nullable: true, defaultValueSql: "0"),
                    ALLOWEDSETTLEMENTDAYS = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "2"),
                    ALLOWEDOCP = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    RECEIPTCOUNTDOWNTIME = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "20"),
                    ENABLED = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    HASINSTANTCONFIRMATION = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    ALLOWEDTOPOSTMERCHANTNAME = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    ENABLETRANSACTIONINCUTOFF = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.Terminals", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_MerchId",
                schema: "DBO",
                table: "TERMINALS",
                column: "MERCHID");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_TermId",
                schema: "DBO",
                table: "TERMINALS",
                column: "TERMID");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_TermIdMerchId",
                schema: "DBO",
                table: "TERMINALS",
                columns: new[] { "TERMID", "MERCHID" });

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_TermIdMerchIdEnabled",
                schema: "DBO",
                table: "TERMINALS",
                columns: new[] { "TERMID", "MERCHID", "ENABLED" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TERMINALS",
                schema: "DBO");
        }
    }
}
