using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class ChangeDataTypeAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WALLETACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TARGETWALLETACCOUNTNO",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTNO",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HOSTKEY",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SPECIALNUMBER",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEBIN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(6)",
                maxLength: 6,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(6)",
                oldMaxLength: 6,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKTID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECURITYCONTROL",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKSOURCEPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHSOURCEPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTSOURCEPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDHOLDERNAME",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPROVALCODE",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONKINDSTEP",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONKINDREVERSED",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYRESPONSETIMES",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBRESPONSETIMES",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "TRANSACTIONIDS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "USERTID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALNAME",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFILLTRANSACTIONID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCEID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ECHARGEID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHARGETYPE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYNAME",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDHOLDERMOBILENO",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NOTIFICATIONDATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TODATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERSONTYPE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAMEFAMILY",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FROMDATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TODATE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FROMDATE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SPECIALNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKTRACKINGNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FULLNAME",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTACCOUNT",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITIBAN",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DATE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONNUMBER",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECIEVERNATIONALCODE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECIEVERNAMEORCOMPANYTYPE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECIEVERFAMILYNAMEORCOMPANYNAME",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSTRUCTIONID",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONNUMBER",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MONEYSOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTBANKCODE",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USEDCOSTS",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(1500)",
                maxLength: 1500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1500)",
                oldMaxLength: 1500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TYPE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ASSURANCESERIALS",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "VARCHAR2(1500)",
                maxLength: 1500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1500)",
                oldMaxLength: 1500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTZONE",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IDENTIFIER",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTIBAN",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNIQUEID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOOLID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOOLCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCUSERID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCTOOLID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCTOOLCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERLASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERFULLNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERFIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTNATIONALCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVERFULLNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTBILLNUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WORKINGDATE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDOCUMENTITEMDESCRIPTION",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTBANKID",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCALTRANSACTIONTIME",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCALTRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ISSUANCEDATE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONDOCUMENTITEMDESCRIPTION",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "CURRENCYCODE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERTID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ECHARGEID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFRENCENUMBER",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERMONEYBILLNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SPECIALNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKTRACKINGNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FULLNAME",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDTOENDID",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTACCOUNT",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITIBAN",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONBILLNUMBER",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVERFULLNAME",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDTOENDID",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMTYPE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDPAYMENTID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDDOCNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDARYBILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERSIANNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALID",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MAKNACODE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ISSUEDATE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREDATE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENGLISHNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBERS",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CRMNO",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDGROUPNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERTODESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERFROMDESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESDEPOSITNAME",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERTODESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERFROMDESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCARDNAME",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REMAININGAMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSTALLATIONNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTCARDHOLDERNAME",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTCARDHOLDERFAMILY",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDSERIAL",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CARDREALAMOUNT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDPIN",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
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
                name: "USERAGENT",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PLATFORM",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PHONENUMBER",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEVICEID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACK2",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PINBLOCK",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTIDENTIFICATION",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLIDENTIFICATION",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "TYPE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTNUMBER",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NODEID",
                schema: "TRANSACTION",
                table: "HEARTBEATS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEFILEPATH",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITCOMMISSION",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSIT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFUNDDEPOSIT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENAME",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DISCOUNTPERCENT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONFILEPATH",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHECKSUM",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLNUMBER",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHEBAID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAHABCD",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OPENDATE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCD",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LEGALID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FOLLOWCODERESPONSE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FOLLOWCODEREQUEST",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITTYPE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKCODE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTSTATE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTNATURE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAFTEHREQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROMISSORYID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAFTEHREQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROMISSORYID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAFTEHREQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROMISSORYID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERMONEYBILLNUMBER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERCUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILEUNIQUEIDENTIFIER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STEPID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OPERATIONID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MODULESECTION",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXECUTORZONE",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTURL",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDER",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGIONINDEX",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESC",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHINDEX",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SCORESTORAGETYPE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RETURNTERM",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WITHDRAWTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PORT",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERSONCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PASSWORD",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LETTERNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LETTERCAUSE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BLOCKTYPES",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BLOCKORUNBLOCKLETTERID",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BLOCKLETTERNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCERECEIVEDTYPE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCERECEIVEDNUMBER",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEPAYMENTTYPE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEPAYMENTNUMBER",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDEXCHANGERATE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDCURRENCYAMOUNT",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTEXCHANGERATE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTCURRENCYAMOUNT",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXCHANGETYPE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MANUALID",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOANTYPECODE",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GRANTDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOOLCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCETOOLID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SETTLEMENTTYPE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SETTLEMENTSTATUS",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldDefaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONTOOLID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEORREVERSE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTNUMBER",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMVALUE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMTYPE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMMISSIONCODE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TYPEOFCREDITORCUSTOMER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERI",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAYADNUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DATE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CURRENCYSWIFTCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORPOSTALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORNATIONALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORMOBILENUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMMITTEDDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERPOSTALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERNATIONALITYISOCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERNATIONALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERNAME",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERMOBILENUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERLASTNAME",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERADDRESS",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDER",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYCODE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIALNUM",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGIONINDEX",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTITEMS",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYCODE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHINDEX",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VERIFYINDEX",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTCODE",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILE",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDHOLDERMOBILENO",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQCOUNTER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILE",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDSERIAL",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDPIN",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAHABID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERVICENAME",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IDCODE",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERTYPE",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOIBAN",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIESNO",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIALNO",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAYADID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REASON",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FROMIBAN",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAHABID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IDCODE",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHALLENGECODE",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACTIVATIONTICKETID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEIBAN",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAYADID",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CASHTYPE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDTOENDID",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "VARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BTMEXCEPTIONPOOLS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "BTMEXCEPTIONPOOLS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILE",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RIAL",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGIONINDEX",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERIOD",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ORGANIZATIONTYPE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYCODE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHINDEX",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDER",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHARGEMOBILENUMBER",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXECUTORZONE",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CALLBACKURL",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ASYNCQADDRESS",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCEPTABLERSCODES",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "ASYNCINQUIRYID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_FILE",
                type: "VARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ASYNCINQUIRYID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_DETAIL",
                type: "VARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERBILLNUMBER",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCENUMBER",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDEADLINE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDATE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCECOMPANY",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKSHARE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCENUMBER",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDEADLINE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDATE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCECOMPANY",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKSHARE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOKENID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDPAYMENTID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDDOCNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDARYBILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESCROWACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOKENID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCACCNO",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCECOMMENT",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDPAYMENTID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDDOCNUMBER",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REDIRECTADDRESS",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESCROWCOMMENT",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESCROWACCNO",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBER",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTTIMESTAMP",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHUSERNAME",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WALLETACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TARGETWALLETACCOUNTNO",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTNO",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HOSTKEY",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "WALLETTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SPECIALNUMBER",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEBIN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(6)",
                maxLength: 6,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(6)",
                oldMaxLength: 6,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKTID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECURITYCONTROL",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKSOURCEPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHSOURCEPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTSOURCEPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDHOLDERNAME",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPROVALCODE",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONKINDSTEP",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONKINDREVERSED",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYRESPONSETIMES",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBRESPONSETIMES",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "TRANSACTIONIDS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "USERTID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALNAME",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFILLTRANSACTIONID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCEID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ECHARGEID",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHARGETYPE",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYNAME",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDHOLDERMOBILENO",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NOTIFICATIONDATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TODATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERSONTYPE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALID",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAMEFAMILY",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FROMDATE",
                schema: "TRANSACTION",
                table: "TAXPAYERBANKREQUESTDETAIL",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TODATE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FROMDATE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SPECIALNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKTRACKINGNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FULLNAME",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTACCOUNT",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITIBAN",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DATE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONNUMBER",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECIEVERNATIONALCODE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECIEVERNAMEORCOMPANYTYPE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECIEVERFAMILYNAMEORCOMPANYNAME",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSTRUCTIONID",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONNUMBER",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MONEYSOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTBANKCODE",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USEDCOSTS",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(1500)",
                maxLength: 1500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1500)",
                oldMaxLength: 1500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TYPE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ASSURANCESERIALS",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                type: "NVARCHAR2(1500)",
                maxLength: 1500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1500)",
                oldMaxLength: 1500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTZONE",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IDENTIFIER",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTIBAN",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNIQUEID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOOLID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOOLCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCUSERID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCTOOLID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCTOOLCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERLASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERFULLNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERFIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTNATIONALCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVERFULLNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTBILLNUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WORKINGDATE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDOCUMENTITEMDESCRIPTION",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NCLOB",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTBANKID",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCALTRANSACTIONTIME",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCALTRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ISSUANCEDATE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONDOCUMENTITEMDESCRIPTION",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "CURRENCYCODE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERTID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ECHARGEID",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFRENCENUMBER",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERMONEYBILLNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SPECIALNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKTRACKINGNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAPARAKREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FULLNAME",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDTOENDID",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTACCOUNT",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITIBAN",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONDATE",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONBILLNUMBER",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVERFULLNAME",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDTOENDID",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "PAYASATNAASYNCTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMTYPE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDPAYMENTID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDDOCNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDARYBILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERSIANNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALID",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MAKNACODE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ISSUEDATE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREDATE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENGLISHNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBERS",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CRMNO",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDGROUPNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHNAME",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERTODESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERFROMDESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESDEPOSITNAME",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGTRANSFERFROMCARDTOACCOUNTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERTODESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERFROMDESC",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCARDNAME",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGTRANSFERCARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REMAININGAMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSTALLATIONNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTCARDHOLDERNAME",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTCARDHOLDERFAMILY",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGGETSTATEMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGGETBALANCEDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGGETACCOUNTINFORMATIONDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDSERIAL",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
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

            migrationBuilder.AlterColumn<string>(
                name: "CARDPIN",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGCHARGECARDDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<string>(
                name: "USERAGENT",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PLATFORM",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PHONENUMBER",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHDESTINATIONPAN",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEVICEID",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGCARDINFODETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UNQREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACK2",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHIVACODE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RESULT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PINBLOCK",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN2",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTIDENTIFICATION",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HASHEDCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREYEAR",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPIREMONTH",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENCRYPTCARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CVV2",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTMOBILENUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTEMAIL",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDNUMBER",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLIDENTIFICATION",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGBILLPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<string>(
                name: "TYPE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNT",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTNUMBER",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NODEID",
                schema: "TRANSACTION",
                table: "HEARTBEATS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEFILEPATH",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSITCOMMISSION",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEDEPOSIT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFUNDDEPOSIT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENAME",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DISCOUNTPERCENT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONFILEPATH",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHECKSUM",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLNUMBER",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHEBAID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAHABCD",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OPENDATE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCD",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LEGALID",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FOLLOWCODERESPONSE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FOLLOWCODEREQUEST",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITTYPE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKCODE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTSTATE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTNATURE",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAFTEHREQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROMISSORYID",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAFTEHREQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROMISSORYID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYV3TRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAFTEHREQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROMISSORYID",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FINALIZEPROMISSORYHOVITAV3TRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERMONEYBILLNUMBER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDERCUSTOMERNUMBER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILEUNIQUEIDENTIFIER",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTURL",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STEPID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OPERATIONID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MODULESECTION",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXECUTORZONE",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTURL",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDER",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGIONINDEX",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NATIONALCODE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESC",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHINDEX",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SCORESTORAGETYPE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RETURNTERM",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "DEPOSITUSAGETRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WITHDRAWTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PORT",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERSONCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PASSWORD",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LETTERNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LETTERCAUSE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BLOCKTYPES",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BLOCKORUNBLOCKLETTERID",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BLOCKLETTERNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCERECEIVEDTYPE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCERECEIVEDNUMBER",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEPAYMENTTYPE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEPAYMENTNUMBER",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDEXCHANGERATE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDCURRENCYAMOUNT",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTEXCHANGERATE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTCURRENCYAMOUNT",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXCHANGETYPE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MANUALID",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOANTYPECODE",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GRANTDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOOLCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCETOOLID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SETTLEMENTTYPE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SETTLEMENTSTATUS",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldDefaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NCLOB",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONTOOLID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEORREVERSE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTNUMBER",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMVALUE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMTYPE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMMISSIONCODE",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TYPEOFCREDITORCUSTOMER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERI",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAYADNUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DATE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CURRENCYSWIFTCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORPOSTALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORNATIONALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORMOBILENUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CREDITORDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMMITTEDDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERPOSTALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERNATIONALITYISOCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERNATIONALCODE",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERNAME",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERMOBILENUMBER",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERLASTNAME",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARRIERADDRESS",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDER",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYCODE",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIALNUM",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGIONINDEX",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTITEMS",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PIN",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYCODE",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHINDEX",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VERIFYINDEX",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTCODE",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILE",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDHOLDERMOBILENO",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APPNAME",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQCOUNTER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILE",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDSERIAL",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CARDPIN",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAHABID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERVICENAME",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IDCODE",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERTYPE",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOIBAN",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIESNO",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIALNO",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAYADID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REASON",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FROMIBAN",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "NCLOB",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAHABID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IDCODE",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHALLENGECODE",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACTIVATIONTICKETID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEIBAN",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAYADID",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CASHTYPE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDTOENDID",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BTMEXCEPTIONPOOLS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "TRANSACTION",
                table: "BTMEXCEPTIONPOOLS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINAL",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SEQNUMBER",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILE",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MASKCARDNUMBER",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTIP",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLIDENTIFICATIONARG",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RIAL",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGIONINDEX",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PERIOD",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ORGANIZATIONTYPE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COMPANYCODE",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHINDEX",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLID",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACENO",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALTYPE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TERMINALCODE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SENDER",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTTIME",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTDATE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENO",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVEDDT",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PRODUCTID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAN",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JWTTOKEN",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GUID",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CHARGEMOBILENUMBER",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXECUTORZONE",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CALLBACKURL",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ASYNCQADDRESS",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACCEPTABLERSCODES",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "ASYNCINQUIRYID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_FILE",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ASYNCINQUIRYID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_DETAIL",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSFERBILLNUMBER",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCENUMBER",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDEADLINE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDATE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCECOMPANY",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKSHARE",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SERIAL",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCENUMBER",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDEADLINE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCEDATE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INSURANCECOMPANY",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CUSTOMERACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKSHARE",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKACCOUNT",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONCODE",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOKENID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCEACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDPAYMENTID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDDOCNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDARYBILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESCROWACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BILLSERIALNUMBER",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TOKENID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SRCACCNO",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCECOMMENT",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDPAYMENTID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SECONDDOCNUMBER",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REDIRECTADDRESS",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYMENTID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESCROWCOMMENT",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESCROWACCNO",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCNUMBER",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTTIMESTAMP",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRANCHUSERNAME",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
