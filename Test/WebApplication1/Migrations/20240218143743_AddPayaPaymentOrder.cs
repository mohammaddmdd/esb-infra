using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class AddPayaPaymentOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "TRANSACTION");

            migrationBuilder.CreateTable(
                name: "PAYAPAYMENTORDER",
                schema: "TRANSACTION",
                columns: table => new
                {
                    FILENAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    FILESTATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    MESSAGEIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    CREATIONDATETIME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    NUMBEROFTRANSACTIONS = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    TOTALINTERBANKSETTLEMENTCCY = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    TOTALINTERBANKSETTLEMENTTEXT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    INTERBANKSETTLEMENTDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    SETTLEMENTMETHOD = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    PAYMENTTYPESERVICELEVEL = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileName", x => x.FILENAME);
                });

            migrationBuilder.CreateTable(
                name: "PAYAPAYMENTORDERDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    FILENAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    INSTRUCTIONIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    ENDTOENDIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    TRANSACTIONIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    CCY = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    INTERBANKSETTLEMENTAMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    CHARGEBEARER = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    DEBTORFULLNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    DEBTORADDRESSLINE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    DEBTORCOUNTRY = table.Column<string>(type: "NVARCHAR2(2)", maxLength: 2, nullable: false),
                    DEBTORIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    DEBTORIDTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    DEBTORIBAN = table.Column<string>(type: "NVARCHAR2(26)", maxLength: 26, nullable: false),
                    DEBTORBIC = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false),
                    CREDITORBIC = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false),
                    CREDITORFULLNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    CREDITORADDRESSLINE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    CREDITORCOUNTRY = table.Column<string>(type: "NVARCHAR2(2)", maxLength: 2, nullable: false),
                    CREDITORIDENTIFICATION = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    CREDITORIDTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    CREDITORIBAN = table.Column<string>(type: "NVARCHAR2(26)", maxLength: 26, nullable: false),
                    REMITTANCEINFORMATION = table.Column<string>(type: "NVARCHAR2(4)", maxLength: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileNameInDetails", x => x.FILENAME);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayaPaymentOrder_FileName",
                schema: "TRANSACTION",
                table: "PAYAPAYMENTORDER",
                column: "FILENAME");

            migrationBuilder.CreateIndex(
                name: "IX_PayaPaymentOrderDetails_FileName",
                schema: "TRANSACTION",
                table: "PAYAPAYMENTORDERDETAILS",
                column: "FILENAME");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PAYAPAYMENTORDER",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PAYAPAYMENTORDERDETAILS",
                schema: "TRANSACTION");
        }
    }
}
