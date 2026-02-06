using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class IPGTransactionsChangeTypeTermId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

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

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(2000)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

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

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldNullable: true);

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
