using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class ChangeDataTypeAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "INCOMINGNAME",
                schema: "DBO",
                table: "TRANSFORMHEADER",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONKINDS",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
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
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                type: "VARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                type: "VARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXECUTERZONE",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                type: "VARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CORRELATIONID",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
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
                table: "TRANSACTIONMAPPINGS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "TRANSACTIONID",
                type: "VARCHAR2(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "THROTTLES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCERSCODE",
                schema: "DBO",
                table: "THIRDPARTYMSGMAPPINGS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCENAME",
                schema: "DBO",
                table: "THIRDPARTYMSGMAPPINGS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PUBLICKEY",
                schema: "DBO",
                table: "TERMINALS",
                type: "VARCHAR2(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPONENT",
                schema: "DBO",
                table: "TERMINALS",
                type: "VARCHAR2(1024)",
                maxLength: 1024,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1024)",
                oldMaxLength: 1024,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "DBO",
                table: "TERMINALS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "TERMINALS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "STATICVALUES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "STATICVALUES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "STATICVALUES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "VALUE",
                schema: "DBO",
                table: "STATICHEADER",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ZONE",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "SCOPES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "SCOPES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "RESULTMESSAGES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "FAMESSAGE",
                schema: "DBO",
                table: "RESULTMESSAGES",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "ENMESSAGE",
                schema: "DBO",
                table: "RESULTMESSAGES",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "RESPONSERSCODE",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTIP",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYRESPONSETIMES",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYIP",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYENDPOINTURL",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HTTPREQUESTCALLTYPE",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBRESPONSETIMES",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "THUMBPRINT",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CERTIFICATEPASSWORD",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ADDRESS",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "RESPONSHEADER",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEKEY",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "PATTERN",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "VARCHAR2(3998)",
                maxLength: 3998,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(3998)",
                oldMaxLength: 3998,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MACHINENAME",
                schema: "DBO",
                table: "NODES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "IP",
                schema: "DBO",
                table: "NODES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "WSDLPATH",
                schema: "DBO",
                table: "MODULES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOAPTARGETNAMESPACE",
                schema: "DBO",
                table: "MODULES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MODULES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MODULESECTION",
                schema: "DBO",
                table: "MODULES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "AUTHENTICATIONSCHEMA",
                schema: "DBO",
                table: "MODULES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                schema: "DBO",
                table: "MODULEENDPOINTS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEENDPOINTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USINGVERSION",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTENDPOINT_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PARENTSTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATOR_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ATTACHPATH",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "VALUEPLACE",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PROPVALUEPATHS",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "PROPNAME",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "VALUE",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PARAMTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "PARAMETER",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KIND",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CONDITION",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MAPPINGAREA",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPCLIENTS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ZONE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(string),
                oldType: "VARCHAR(100)",
                oldMaxLength: 100,
                oldDefaultValue: "Dmz");

            migrationBuilder.AlterColumn<string>(
                name: "SOAPOUTPUTTAG",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOAPACTION",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAMESESSIONPATTERN",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RSCODEPATH",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OPERATIONID",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "NOLOGITEMS",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATORNAMESPACE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIRCUITBREAKERFAILINGHTTPSTATUSCODES",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEVALIDRESPONSE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEID",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEEXPIRETIME",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APIURL",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(700)",
                maxLength: 700,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(700)",
                oldMaxLength: 700);

            migrationBuilder.AlterColumn<string>(
                name: "APINAME",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "REPLACEPATTERN",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGEXROLL_ID",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "REGEXINPUT",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEFAULTVALUE",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "MODULEAPIPOSTMANS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "MODULEAPIPOSTMANITEMS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIPOSTMANITEMS",
                type: "VARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKID",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "INPUTSELECTORSTRING",
                schema: "DBO",
                table: "MODULEAPICACHEITEMS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPICACHEITEMS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "APPSETTINGID",
                schema: "DBO",
                table: "MODULEAPIAPPSETTINGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ZONE",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(string),
                oldType: "VARCHAR(100)",
                oldMaxLength: 100,
                oldDefaultValue: "Dmz");

            migrationBuilder.AlterColumn<string>(
                name: "USINGVERSION",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTENDPOINT_ID",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAMESPACE",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ATTACHPATH",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "REPLACEPATTERN",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGEXROLL_ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "REGEXINPUT",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATOR_ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NODE_KEY",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INFRAAPPSETTINGID",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BANK_NAME",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "PATH",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APP_NAME",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ENTITYTYPE",
                schema: "DBO",
                table: "HISTORIES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENTITYID",
                schema: "DBO",
                table: "HISTORIES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACTION",
                schema: "DBO",
                table: "HISTORIES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "HISTORIES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "OUTGOINGNAME",
                schema: "DBO",
                table: "HEADERS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "HEADERS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VERSIONFILE",
                schema: "DBO",
                table: "FILES",
                type: "VARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PATH",
                schema: "DBO",
                table: "FILES",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)");

            migrationBuilder.AlterColumn<string>(
                name: "FILENAME",
                schema: "DBO",
                table: "FILES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)");

            migrationBuilder.AlterColumn<string>(
                name: "QUEUENAME",
                schema: "DBO",
                table: "EXECUTORZONES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "USERNAME",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "ADDRESS",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(800)",
                oldMaxLength: 800);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "WRAPPERMEDIATORID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GROUPID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(800)",
                oldMaxLength: 800);

            migrationBuilder.AlterColumn<string>(
                name: "EVENTBUSTOPICID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "CUSTOMERS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CIRCUITID",
                schema: "DBO",
                table: "CURRENTCIRCUITBREAKERSTATES",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VALIDACCOUNTS",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SSOCLIENTID",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAREDSECRET",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REDIRECTADDRESSES",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIFSTATICPASSWORD",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIFAUTHPASSWORD",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIFAUTHNICKNAME",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHUSERNAME",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHPASSWORD",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHGATETYPE",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHGATEINDEX",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APIKEY",
                schema: "DBO",
                table: "CLIENTS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "IPADDRESS",
                schema: "DBO",
                table: "CLIENTIPS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "ESBAPIID",
                schema: "DBO",
                table: "CLIENTINFOSERVICEMAPPINGS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTINFOSERVICEID",
                schema: "DBO",
                table: "CLIENTINFOSERVICEMAPPINGS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "USERNAME",
                schema: "DBO",
                table: "CLIENTINFOACCESSES",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "IP",
                schema: "DBO",
                table: "CLIENTINFOACCESSES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "GATETYPE",
                schema: "DBO",
                table: "CLIENTINFOACCESSES",
                type: "VARCHAR2(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "CLIENTBUSINESSRULEACCESSES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "CIRCUITEID",
                schema: "DBO",
                table: "CIRCUITBREAKESTATECHANGEHISTORYS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPES",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "BRTPTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "PROPTYPEID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "PROPTITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PROPNAME",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PROPTYPEID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "VARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATORID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULES",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULETEMPLATEID",
                schema: "DBO",
                table: "BUSINESSRULES",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEOUTPUTTYPES",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULEOUTPUTTYPES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "INPUTSELECTORSTRING",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DELETEPATH",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "VARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BRTPROPOPERATORID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRTPROPID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "VARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "BANKVERSIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANK_NAME",
                schema: "DBO",
                table: "BANKVERSIONS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BANKVERSIONS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BANKS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "BANKS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BANKS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "FANAME",
                schema: "DBO",
                table: "BANKBINS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ENNAME",
                schema: "DBO",
                table: "BANKBINS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BANKBINS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "KEY",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "GROUP",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "OUTUSERNAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OUTPASSWORD",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OUTENDPOINTADDRESS",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OUTBONDQUEUENAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INUSERNAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INPASSWORD",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INENDPOINTADDRESS",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INBONDQUEUENAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "CORRELLATIONNAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "AMQUEUEID",
                schema: "DBO",
                table: "AMQUEUENODES",
                type: "VARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(40)",
                oldMaxLength: 40);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "INCOMINGNAME",
                schema: "DBO",
                table: "TRANSFORMHEADER",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONKINDS",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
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
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXECUTERZONE",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CORRELATIONID",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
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
                table: "TRANSACTIONMAPPINGS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "TRANSACTIONID",
                type: "NVARCHAR2(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "THROTTLES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCERSCODE",
                schema: "DBO",
                table: "THIRDPARTYMSGMAPPINGS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "SOURCENAME",
                schema: "DBO",
                table: "THIRDPARTYMSGMAPPINGS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PUBLICKEY",
                schema: "DBO",
                table: "TERMINALS",
                type: "NCLOB",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EXPONENT",
                schema: "DBO",
                table: "TERMINALS",
                type: "NVARCHAR2(1024)",
                maxLength: 1024,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1024)",
                oldMaxLength: 1024,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEPOSITNUMBER",
                schema: "DBO",
                table: "TERMINALS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "TERMINALS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "STATICVALUES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "STATICVALUES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "STATICVALUES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "VALUE",
                schema: "DBO",
                table: "STATICHEADER",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ZONE",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "SCOPES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "SCOPES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "RESULTMESSAGES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "FAMESSAGE",
                schema: "DBO",
                table: "RESULTMESSAGES",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "ENMESSAGE",
                schema: "DBO",
                table: "RESULTMESSAGES",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "RESPONSERSCODE",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTIP",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYRESPONSETIMES",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYIP",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROXYENDPOINTURL",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HTTPREQUESTCALLTYPE",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBRESPONSETIMES",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ESBREQUESTZONE",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "THUMBPRINT",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CERTIFICATEPASSWORD",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ADDRESS",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "RESPONSHEADER",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEKEY",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REQUESTCACHES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "PATTERN",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "VARCHAR(3998)",
                maxLength: 3998,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(3998)",
                oldMaxLength: 3998,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REGEXROLLS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MACHINENAME",
                schema: "DBO",
                table: "NODES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "IP",
                schema: "DBO",
                table: "NODES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "WSDLPATH",
                schema: "DBO",
                table: "MODULES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOAPTARGETNAMESPACE",
                schema: "DBO",
                table: "MODULES",
                type: "varchar2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MODULES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MODULESECTION",
                schema: "DBO",
                table: "MODULES",
                type: "varchar2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "AUTHENTICATIONSCHEMA",
                schema: "DBO",
                table: "MODULES",
                type: "varchar2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                schema: "DBO",
                table: "MODULEENDPOINTS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEENDPOINTS",
                type: "VARCHAR(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USINGVERSION",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "varchar(10)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTENDPOINT_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PARENTSTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATOR_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ATTACHPATH",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "VALUEPLACE",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PROPVALUEPATHS",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "PROPNAME",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "VALUE",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PARAMTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "PARAMETER",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KIND",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CONDITION",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MAPPINGAREA",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CONTENTTYPE",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPCLIENTS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ZONE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldDefaultValue: "Dmz");

            migrationBuilder.AlterColumn<string>(
                name: "SOAPOUTPUTTAG",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SOAPACTION",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SAMESESSIONPATTERN",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RSCODEPATH",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OPERATIONID",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "NOLOGITEMS",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATORNAMESPACE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIRCUITBREAKERFAILINGHTTPSTATUSCODES",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEVALIDRESPONSE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEID",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CACHEEXPIRETIME",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APIURL",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "VARCHAR(700)",
                maxLength: 700,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(700)",
                oldMaxLength: 700);

            migrationBuilder.AlterColumn<string>(
                name: "APINAME",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "REPLACEPATTERN",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGEXROLL_ID",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "REGEXINPUT",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DEFAULTVALUE",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "MODULEAPIPOSTMANS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "MODULEAPIPOSTMANITEMS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIPOSTMANITEMS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKID",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "INPUTSELECTORSTRING",
                schema: "DBO",
                table: "MODULEAPICACHEITEMS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MODULEAPICACHEITEMS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "APPSETTINGID",
                schema: "DBO",
                table: "MODULEAPIAPPSETTINGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ZONE",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldDefaultValue: "Dmz");

            migrationBuilder.AlterColumn<string>(
                name: "USINGVERSION",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTENDPOINT_ID",
                schema: "DBO",
                table: "MEDIATORS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAMESPACE",
                schema: "DBO",
                table: "MEDIATORS",
                type: "VARCHAR(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "MEDIATORS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ATTACHPATH",
                schema: "DBO",
                table: "MEDIATORS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MEDIATORS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "REPLACEPATTERN",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REGEXROLL_ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "REGEXINPUT",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATOR_ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NODE_KEY",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INFRAAPPSETTINGID",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BANK_NAME",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "PATH",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APP_NAME",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ENTITYTYPE",
                schema: "DBO",
                table: "HISTORIES",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENTITYID",
                schema: "DBO",
                table: "HISTORIES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ACTION",
                schema: "DBO",
                table: "HISTORIES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "HISTORIES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "OUTGOINGNAME",
                schema: "DBO",
                table: "HEADERS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MODULEAPISTEPID",
                schema: "DBO",
                table: "HEADERS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VERSIONFILE",
                schema: "DBO",
                table: "FILES",
                type: "varchar(20)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PATH",
                schema: "DBO",
                table: "FILES",
                type: "varchar(500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "FILENAME",
                schema: "DBO",
                table: "FILES",
                type: "varchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "QUEUENAME",
                schema: "DBO",
                table: "EXECUTORZONES",
                type: "VARCHAR(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "USERNAME",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "ADDRESS",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "NVARCHAR2(800)",
                maxLength: 800,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(800)",
                oldMaxLength: 800);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "EVENTBUSTOPICS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "WRAPPERMEDIATORID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GROUPID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "NVARCHAR2(800)",
                maxLength: 800,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(800)",
                oldMaxLength: 800);

            migrationBuilder.AlterColumn<string>(
                name: "EVENTBUSTOPICID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "CUSTOMERS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CIRCUITID",
                schema: "DBO",
                table: "CURRENTCIRCUITBREAKERSTATES",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VALIDACCOUNTS",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SSOCLIENTID",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SHAREDSECRET",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REDIRECTADDRESSES",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MOBILENUMBER",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIFSTATICPASSWORD",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIFAUTHPASSWORD",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIFAUTHNICKNAME",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHUSERNAME",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHPASSWORD",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHGATETYPE",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BASICAUTHGATEINDEX",
                schema: "DBO",
                table: "CLIENTS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "APIKEY",
                schema: "DBO",
                table: "CLIENTS",
                type: "varchar2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "IPADDRESS",
                schema: "DBO",
                table: "CLIENTIPS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "ESBAPIID",
                schema: "DBO",
                table: "CLIENTINFOSERVICEMAPPINGS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "CLIENTINFOSERVICEID",
                schema: "DBO",
                table: "CLIENTINFOSERVICEMAPPINGS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "USERNAME",
                schema: "DBO",
                table: "CLIENTINFOACCESSES",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "IP",
                schema: "DBO",
                table: "CLIENTINFOACCESSES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "GATETYPE",
                schema: "DBO",
                table: "CLIENTINFOACCESSES",
                type: "NVARCHAR2(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "CLIENTBUSINESSRULEACCESSES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "CIRCUITEID",
                schema: "DBO",
                table: "CIRCUITBREAKESTATECHANGEHISTORYS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPES",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "BRTPTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "PROPTYPEID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "PROPTITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PROPNAME",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PROPTYPEID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "MEDIATORID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULES",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULETEMPLATEID",
                schema: "DBO",
                table: "BUSINESSRULES",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEOUTPUTTYPES",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULEOUTPUTTYPES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "INPUTSELECTORSTRING",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DELETEPATH",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "NVARCHAR2(40)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)");

            migrationBuilder.AlterColumn<string>(
                name: "BRTPROPOPERATORID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BRTPROPID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "NVARCHAR2(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "BANKVERSIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANK_NAME",
                schema: "DBO",
                table: "BANKVERSIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BANKVERSIONS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "TITLE",
                schema: "DBO",
                table: "BANKS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NAME",
                schema: "DBO",
                table: "BANKS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BANKS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "FANAME",
                schema: "DBO",
                table: "BANKBINS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ENNAME",
                schema: "DBO",
                table: "BANKBINS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "BANKBINS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "KEY",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "GROUP",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPTION",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "APPSETTINGS",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "OUTUSERNAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OUTPASSWORD",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OUTENDPOINTADDRESS",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OUTBONDQUEUENAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INUSERNAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INPASSWORD",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INENDPOINTADDRESS",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(800)",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(800)",
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INBONDQUEUENAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "CORRELLATIONNAME",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "AMQUEUEID",
                schema: "DBO",
                table: "AMQUEUENODES",
                type: "NVARCHAR2(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(40)",
                oldMaxLength: 40);
        }
    }
}
