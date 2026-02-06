using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "DBO");

            migrationBuilder.CreateTable(
                name: "AMQUEUES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    INBONDQUEUENAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    OUTBONDQUEUENAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CORRELLATIONNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    INENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: true),
                    OUTENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: true),
                    CONCURRENTCONSUMERCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ENABLED = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    LASTMODIFIEDDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    INUSERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    INPASSWORD = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    OUTUSERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    OUTPASSWORD = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    MSGDELIVERYMODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ACKNOWLEDGEMENTMODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ACKNOWLEDGEMENTSTRATEGY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXINCOMINGREQUESTCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXINCOMINGREQUESTCHECKINGINTERVAL = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ISBATCH = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    MAXCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXTIME = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ENABLEDLQCONSUMER = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AMQUEUES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "APPSETTINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    KEY = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    VALUE = table.Column<string>(type: "CLOB", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    GROUP = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ISENCRYPTED = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CONFIGTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AppSettings", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BANKS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.Banks", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULETEMPLATEPROPTYPES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULETEMPLATEPROPTYPES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULETEMPLATES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    RULETYPE = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    WEBSERVICEACCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULETEMPLATES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CIRCUITBREAKESTATECHANGEHISTORYS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CIRCUITSTATE = table.Column<string>(type: "NCLOB", nullable: true),
                    CIRCUITBREAKER = table.Column<string>(type: "NCLOB", nullable: true),
                    CIRCUITEID = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    LASTCHANGESTATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REPORTERNODEID = table.Column<string>(type: "NCLOB", nullable: true),
                    FAILURECODE = table.Column<string>(type: "NCLOB", nullable: true),
                    FAILURECONTENT = table.Column<string>(type: "NCLOB", nullable: true),
                    CIRCUITBREAKERSTATECHANGER = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.CircuitbreakeStateChangeHistorys", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTINFOACCESSES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    USERNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    IP = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    GATETYPE = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false),
                    ACCESS = table.Column<string>(type: "NCLOB", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTINFOACCESSES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTINFOSERVICEMAPPINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ESBAPIID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    CLIENTINFOSERVICEID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTINFOSERVICEMAPPINGS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CURRENTCIRCUITBREAKERSTATES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CIRCUITID = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    CREATIONDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    LASTUPDATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    BROKENMEDIATOR = table.Column<string>(type: "NCLOB", nullable: true),
                    REPORTERNODEID = table.Column<string>(type: "NCLOB", nullable: true),
                    CIRCUITSTATE = table.Column<string>(type: "NCLOB", nullable: true),
                    FAILURECODE = table.Column<string>(type: "NCLOB", nullable: true),
                    FAILURECONTENT = table.Column<string>(type: "NCLOB", nullable: true),
                    CIRCUITBREAKERSTATECHANGER = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.CurrentCircuitBreakerStates", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CUSTOMERS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    REGISTERDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    ENABLED = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CUSTOMERS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "EVENTBUSTOPICS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    ADDRESS = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: false),
                    LASTMODIFYDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    USERNAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    PASSWORD = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EVENTBUSTOPICS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "EXECUTORZONES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    QUEUENAME = table.Column<string>(type: "VARCHAR(50)", maxLength: 50, nullable: false),
                    ISPROXYZONE = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ExecutorZones", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "FILES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    PATH = table.Column<string>(type: "varchar(500)", nullable: false),
                    FILENAME = table.Column<string>(type: "varchar(100)", nullable: false),
                    VERSIONINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSIONFILE = table.Column<string>(type: "varchar(20)", nullable: true),
                    ISLATESTVERSION = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    BASE64FILE = table.Column<string>(type: "CLOB", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.File", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HISTORIES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    ENTITYTYPE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ENTITYID = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFERENCEID = table.Column<string>(type: "NCLOB", nullable: true),
                    ACTION = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    USERID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    NEWDATA = table.Column<string>(type: "NCLOB", nullable: true),
                    OLDDATA = table.Column<string>(type: "NCLOB", nullable: true),
                    DATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.Histories", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MODULES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    SOAPTARGETNAMESPACE = table.Column<string>(type: "varchar2(200)", maxLength: 200, nullable: true),
                    MODULETYPE = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    MODULESECTION = table.Column<string>(type: "varchar2(200)", maxLength: 200, nullable: false),
                    AUTHENTICATIONSCHEMA = table.Column<string>(type: "varchar2(500)", maxLength: 500, nullable: false),
                    ESBCONNECTIONTYPE = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    WSDLPATH = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "REFERENCENUMBERS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REFERENCENUMBERS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "REGEXROLLS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    PATTERN = table.Column<string>(type: "VARCHAR(3998)", maxLength: 3998, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REGEXROLLS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "REQUESTCACHES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    HTTPSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    EXPIREDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CACHEKEY = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    CONTENTTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RESPONSHEADER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ISCLIENTCACHE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REQUESTCACHES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "REQUESTENDPOINTS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ADDRESS = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    THUMBPRINT = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    INCLUDECERTIFICATE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REQUESTENDPOINTS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RESULTMESSAGES",
                schema: "DBO",
                columns: table => new
                {
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FAMESSAGE = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: false),
                    ENMESSAGE = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RESULTMESSAGES", x => x.RSCODE);
                });

            migrationBuilder.CreateTable(
                name: "SCOPES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SCOPES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SMSNOTIFSTATUS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    ZONE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    ISACTIVESMS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ISACTIVENOTIF = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMSNOTIFSTATUS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SYSTEMSETTINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ENCRYPTIONKEY = table.Column<string>(type: "NCLOB", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYSTEMSETTINGS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "THROTTLES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    DATA = table.Column<string>(type: "NCLOB", nullable: true),
                    DATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.Throttles", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRANSACTIONID",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSACTIONID", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRANSACTIONMAPPINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SEQUENCENUMBER = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    TRANSACTIONDATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INTERNALREFNUMBER = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 0L),
                    INTERNALSEQUENCECOUNTER = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 0L),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSACTIONMAPPINGS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    BATCHTRANSACTION = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true),
                    EXECUTERZONE = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true),
                    TRANSACTIONKINDS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CORRELATIONID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.TransactionsFailedToProcessOverQueues", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULETEMPLATEPROPOPERATORS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    PROPTYPEID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    TITLE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    INPUTTYPE = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULETEMPLATEPROPOPERATORS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEPROPOPERATORS_BUSINESSRULETEMPLATEPROPTYPES_PROPTYPEID",
                        column: x => x.PROPTYPEID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATEPROPTYPES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    BUSINESSRULETEMPLATEID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    GENERALERROR = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SPECIALERROR = table.Column<string>(type: "NCLOB", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULES_BUSINESSRULETEMPLATES_BUSINESSRULETEMPLATEID",
                        column: x => x.BUSINESSRULETEMPLATEID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATES",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULETEMPLATEPROPS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    BRTID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    PROPTYPEID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    PROPNAME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    PROPTITLE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULETEMPLATEPROPS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEPROPS_BUSINESSRULETEMPLATEPROPTYPES_PROPTYPEID",
                        column: x => x.PROPTYPEID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATEPROPTYPES",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEPROPS_BUSINESSRULETEMPLATES_BRTID",
                        column: x => x.BRTID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATES",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    BRTID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    BRTPTID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplatePropTypeMaps", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEPROPTYPEMAPS_BUSINESSRULETEMPLATEPROPTYPES_BRTPTID",
                        column: x => x.BRTPTID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATEPROPTYPES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEPROPTYPEMAPS_BUSINESSRULETEMPLATES_BRTID",
                        column: x => x.BRTID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    APIKEY = table.Column<string>(type: "varchar2(50)", maxLength: 50, nullable: false),
                    PUBLICKEY = table.Column<string>(type: "CLOB", maxLength: 8000, nullable: true),
                    ENABLED = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    REGISTERDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CUSTOMERID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CRYPTOGRAPHYRESPONSEPUBLICKEY = table.Column<string>(type: "NCLOB", nullable: true),
                    CIFAUTHNICKNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CIFAUTHPASSWORD = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    BASICAUTHUSERNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    BASICAUTHPASSWORD = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    BASICAUTHGATEINDEX = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BASICAUTHGATETYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REDIRECTADDRESSES = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    ARDINVOICEVERIFICATIONTIMEOUT = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SHAREDSECRET = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ORGANIZATIONCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    VALIDACCOUNTS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SSOCLIENTID = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CIFSTATICPASSWORD = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CLIENTS_CUSTOMERS_CUSTOMERID",
                        column: x => x.CUSTOMERID,
                        principalSchema: "DBO",
                        principalTable: "CUSTOMERS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPIS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    APINAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    APIURL = table.Column<string>(type: "VARCHAR(700)", maxLength: 700, nullable: false),
                    SOAPACTION = table.Column<string>(type: "VARCHAR(500)", maxLength: 500, nullable: true),
                    OPERATIONID = table.Column<string>(type: "VARCHAR(150)", maxLength: 150, nullable: false),
                    NOLOGITEMS = table.Column<string>(type: "VARCHAR(150)", maxLength: 150, nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    METHODTYPE = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    SOAPOUTPUTTAG = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: true),
                    MEDIATORNAMESPACE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    IRREVERSIBLEMEDIATOR = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: true),
                    ZONE = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false, defaultValue: "Dmz"),
                    REQUESTTIMEOUT = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    EXECUTEMODE = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    SKIPFAILEDREVERSE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ENABLECACHING = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    CACHEVALIDRESPONSE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CACHEEXPIRETIME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CACHEID = table.Column<string>(type: "VARCHAR(50)", maxLength: 50, nullable: true),
                    ENABLETRANSACTIONGROUP = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ENABLETRANSACTIONREVERSEGROUP = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    COUNTTRANSACTIONGROUP = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    REVERSEGROUPCONFIG = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    RUNNINGSTRATEGY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    LASTITERATIONMEDIATORINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    MAXCOUNTINGROUPSERVICES = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    SAMESESSIONPATTERN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    INSERTREQUESTBODY = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    INSERTRESPONSEBODY = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    ISIGNORECOOKIE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ISCIRCUITBREAKERACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    CIRCUITBREAKERFAILINGHTTPSTATUSCODES = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CIRCUITBREAKERTIMETOWAITTOCHANGESTATEASHALFOPENINSECONDS = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    CIRCUITBREAKERFAILURETRESHHOLDONCLOSEDSTATE = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    RSCODEPATH = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    VALIDATEREQUESTBYINPUTTYPE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    SENDACKBEFOREPROCESS = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    MONITORINGDAYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MONITORINGFAILUREPERCENTTHRESHHOLD = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MONITORINGRESPONSETIMETHRESHHOLD = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MONITORINGTIMEPERIODINMINUTE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ACCEPTABLEMONITORINGSTATUSCODES = table.Column<string>(type: "NCLOB", nullable: true),
                    CHECKONMONITORING = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    MAXIMUMMONITORINGCAREPERCENTAGE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CLONEFROMAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPIS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPIS_MODULES_MODULEID",
                        column: x => x.MODULEID,
                        principalSchema: "DBO",
                        principalTable: "MODULES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MODULEENDPOINTS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    URL = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    CERTIFICATE = table.Column<byte[]>(type: "BLOB", nullable: true),
                    CONTENTTYPE = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: true),
                    SSLPOLICY = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)3),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEENDPOINTS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEENDPOINTS_MODULES_MODULEID",
                        column: x => x.MODULEID,
                        principalSchema: "DBO",
                        principalTable: "MODULES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEDIATORS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    NAMESPACE = table.Column<string>(type: "VARCHAR(500)", maxLength: 500, nullable: false),
                    ZONE = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false, defaultValue: "Dmz"),
                    SKIPPROVIDERERRORS = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    REVERSIBLE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTENDPOINT_ID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    ATTACHPATH = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTTIMEOUT = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    MODIFYDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    MEDIATORTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    USINGVERSION = table.Column<string>(type: "VARCHAR(10)", maxLength: 10, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEDIATORS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MEDIATORS_REQUESTENDPOINTS_REQUESTENDPOINTID",
                        column: x => x.REQUESTENDPOINT_ID,
                        principalSchema: "DBO",
                        principalTable: "REQUESTENDPOINTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "THIRDPARTYMSGMAPPINGS",
                schema: "DBO",
                columns: table => new
                {
                    SOURCENAME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    SOURCERSCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    IPGRSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ThirdPartyMsgMappings", x => new { x.SOURCENAME, x.SOURCERSCODE });
                    table.ForeignKey(
                        name: "FK_THIRDPARTYMSGMAPPINGS_RESULTMESSAGES_IPGRSCODE",
                        column: x => x.IPGRSCODE,
                        principalSchema: "DBO",
                        principalTable: "RESULTMESSAGES",
                        principalColumn: "RSCODE");
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULEOUTPUTTYPES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    ITEMS = table.Column<string>(type: "NCLOB", nullable: true),
                    ISBLACKLIST = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    BUSINESSRULEID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULEOUTPUTTYPES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEOUTPUTTYPES_BUSINESSRULES_BUSINESSRULEID",
                        column: x => x.BUSINESSRULEID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULES",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULEITEMS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    BUSINESSRULEID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    BRTPROPID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    BRTPROPOPERATORID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    INPUTPLACE = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    INPUTSELECTORSTRING = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    SPECIFICERROR = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    EXPECTEDVALUE = table.Column<string>(type: "NCLOB", nullable: true),
                    DELETEPATH = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ISMANDETORY = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULEITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEITEMS_BUSINESSRULES_BUSINESSRULEID",
                        column: x => x.BUSINESSRULEID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULES",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEITEMS_BUSINESSRULETEMPLATEPROPOPERATORS_BRTPROPOPERATORID",
                        column: x => x.BRTPROPOPERATORID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATEPROPOPERATORS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEITEMS_BUSINESSRULETEMPLATEPROPS_BRTPROPID",
                        column: x => x.BRTPROPID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATEPROPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTACCOUNTS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ACCOUNTNO = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ClientAccounts", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CLIENTACCOUNTS_CLIENTS_CLIENTID",
                        column: x => x.CLIENTID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "CLIENTBUSINESSRULEACCESSES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    PARENTID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CHILDID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CANCREATE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CANREAD = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CANUPDATE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CANUPDATEMETADATA = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    CANDELETE = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ClientBusinessRuleAccesses", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CLIENTBUSINESSRULEACCESSES_CLIENTS_CHILDID",
                        column: x => x.CHILDID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTIPS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    IPADDRESS = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTIPS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CLIENTIPS_CLIENTS_CLIENTID",
                        column: x => x.CLIENTID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "INVOICES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    RELATEDINVOICEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INVOICESTATE = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    FROMDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TODATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    DISCOUNTPERCENTAGE = table.Column<float>(type: "BINARY_FLOAT", nullable: false),
                    TOTALCOST = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    AGREEDCOST = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INVOICES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_INVOICES_CLIENTS_CLIENTID",
                        column: x => x.CLIENTID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SUBSCRIPTIONS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBSCRIPTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONS_CLIENTS_CLIENTID",
                        column: x => x.CLIENTID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONS_MODULES_MODULEID",
                        column: x => x.MODULEID,
                        principalSchema: "DBO",
                        principalTable: "MODULES",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPIAPPSETTINGS",
                schema: "DBO",
                columns: table => new
                {
                    APPSETTINGID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ModuleApiAppSettings", x => new { x.APPSETTINGID, x.MODULEAPIID });
                    table.ForeignKey(
                        name: "FK_MODULEAPIAPPSETTINGS_APPSETTINGS_APPSETTINGID",
                        column: x => x.APPSETTINGID,
                        principalSchema: "DBO",
                        principalTable: "APPSETTINGS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MODULEAPIAPPSETTINGS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPICACHEITEMS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INPUTSELECTORSTRING = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPICACHEITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPICACHEITEMS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPIINPUTOUTPUTTYPES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    BANKID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    CS = table.Column<string>(type: "NCLOB", nullable: true),
                    DLL = table.Column<byte[]>(type: "BLOB", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ISOUTPUT = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValueSql: "0"),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPIINPUTOUTPUTTYPES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPIINPUTOUTPUTTYPES_BANKS_BANKID",
                        column: x => x.BANKID,
                        principalSchema: "DBO",
                        principalTable: "BANKS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MODULEAPIINPUTOUTPUTTYPES_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPIPROPS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    DEFAULTVALUE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPIPROPS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPIPROPS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPIREGEXES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MODULEAPI_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REGEXROLL_ID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    LOGPORT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REGEXINPUT = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REPLACEPATTERN = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPIREGEXES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPIREGEXES_MODULEAPIS_MODULEAPI_ID",
                        column: x => x.MODULEAPI_ID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MODULEAPIREGEXES_REGEXROLLS_REGEXROLL_ID",
                        column: x => x.REGEXROLL_ID,
                        principalSchema: "DBO",
                        principalTable: "REGEXROLLS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SCOPEMODULEAPIS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SCOPEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SCOPEMODULEAPIS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SCOPEMODULEAPIS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SCOPEMODULEAPIS_SCOPE_SCOPEID",
                        column: x => x.SCOPEID,
                        principalSchema: "DBO",
                        principalTable: "SCOPES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SOAPMODULEAPIREPLACEITEMS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ITEMROUTE = table.Column<string>(type: "VARCHAR2(400)", maxLength: 400, nullable: false),
                    REPLACENAME = table.Column<string>(type: "VARCHAR2(50)", maxLength: 50, nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SOAPMODULEAPIREPLACEITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SOAPMODULEAPIREPLACEITEMS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULETEMPLATEMEDIATORS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    BRTID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    MEDIATORID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    STEP = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULETEMPLATEMEDIATORS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEMEDIATORS_BUSINESSRULETEMPLATES_BRTID",
                        column: x => x.BRTID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULETEMPLATES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULETEMPLATEMEDIATORS_MEDIATORS_MEDIATORID",
                        column: x => x.MEDIATORID,
                        principalSchema: "DBO",
                        principalTable: "MEDIATORS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "EVENTBUSTOPICMODULEAPIS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    EVENTBUSTOPICID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ACKNOWLEDGEMENTSTRATEGY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PROCESSSTRATEGY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXCONCURRENTREQUEST = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ISBATCH = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    MAXBATCHTIME = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXBATCHCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    WRAPPERMEDIATORID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    GROUPID = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EVENTBUSTOPICMODULEAPIS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_EVENTBUSTOPICMODULEAPIS_EVENTBUSTOPICS_EVENTBUSTOPICID",
                        column: x => x.EVENTBUSTOPICID,
                        principalSchema: "DBO",
                        principalTable: "EVENTBUSTOPICS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EVENTBUSTOPICMODULEAPIS_MEDIATORS_WRAPPERMEDIATORID",
                        column: x => x.WRAPPERMEDIATORID,
                        principalSchema: "DBO",
                        principalTable: "MEDIATORS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EVENTBUSTOPICMODULEAPIS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEDIATORREGEXES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MEDIATOR_ID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    REGEXROLL_ID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    LOGPORT = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    REGEXINPUT = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REPLACEPATTERN = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEDIATORREGEXES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MEDIATORREGEXES_MEDIATORS_MEDIATORID",
                        column: x => x.MEDIATOR_ID,
                        principalSchema: "DBO",
                        principalTable: "MEDIATORS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MEDIATORREGEXES_REGEXROLLS_REGEXROLLID",
                        column: x => x.REGEXROLL_ID,
                        principalSchema: "DBO",
                        principalTable: "REGEXROLLS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPISTEPS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    NAMESPACE = table.Column<string>(type: "VARCHAR2(500)", maxLength: 500, nullable: false),
                    ZONE = table.Column<string>(type: "VARCHAR2(100)", maxLength: 100, nullable: false, defaultValue: "Dmz"),
                    SKIPPROVIDERERRORS = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    REVERSIBLE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTENDPOINT_ID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    ATTACHPATH = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    STEP = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MODULEAPI_ID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MEDIATOR_ID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    USESIMULATOR = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    REQUESTTIMEOUT = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    PERSISTENDPOINTREQ = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ISIGNORECOOKIE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    CRYPTOGRAPHYALGORITHM = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    STEPRUNNINGKIND = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    MEDIATORSTEPKIND = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    USINGVERSION = table.Column<string>(type: "varchar(10)", nullable: true),
                    SENDACKBEFOREPROCESS = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPISTEPS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPS_MEDIATORS_MEDIATORID",
                        column: x => x.MEDIATOR_ID,
                        principalSchema: "DBO",
                        principalTable: "MEDIATORS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPI_ID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPS_REQUESTENDPOINTS_REQUESTENDPOINTID",
                        column: x => x.REQUESTENDPOINT_ID,
                        principalSchema: "DBO",
                        principalTable: "REQUESTENDPOINTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "STATICVALUES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    VALUE = table.Column<string>(type: "NCLOB", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SUBSCRIPTIONID = table.Column<int>(type: "NUMBER(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.StaticValues", x => x.ID);
                    table.ForeignKey(
                        name: "FK_STATICVALUES_CLIENTS_CLIENTID",
                        column: x => x.CLIENTID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_STATICVALUES_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_STATICVALUES_MODULES_MODULEID",
                        column: x => x.MODULEID,
                        principalSchema: "DBO",
                        principalTable: "MODULES",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_STATICVALUES_SUBSCRIPTIONS_SUBSCRIPTIONID",
                        column: x => x.SUBSCRIPTIONID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SUBSCRIPTIONAPIS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SUBSCRIPTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ISRESPONSESIGNMANDATORY = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ISREQUESTENCRYPTIONMANDATORY = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    ISRESPONSEENCRYPTIONMANDATORY = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    PORT = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBSCRIPTIONAPIS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONAPIS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONAPIS_SUBSCRIPTIONS_SUBSCRIPTIONID",
                        column: x => x.SUBSCRIPTIONID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SUBSCRIPTIONENDPOINTS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    WEIGHT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    SUBSCRIPTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MODULEENDPOINTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ORDER = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBSCRIPTIONENDPOINTS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONENDPOINTS_MODULEENDPOINTS_MODULEENDPOINTID",
                        column: x => x.MODULEENDPOINTID,
                        principalSchema: "DBO",
                        principalTable: "MODULEENDPOINTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONENDPOINTS_SUBSCRIPTIONS_SUBSCRIPTIONID",
                        column: x => x.SUBSCRIPTIONID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SUBSCRIPTIONIPLIMITATIONS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SUBSCRIPTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FROMIPADDRESS = table.Column<string>(type: "varchar2(50)", maxLength: 50, nullable: false),
                    TOIPADDRESS = table.Column<string>(type: "varchar2(50)", maxLength: 50, nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBSCRIPTIONIPLIMITATIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONIPLIMITATIONS_SUBSCRIPTIONS_SUBSCRIPTIONID",
                        column: x => x.SUBSCRIPTIONID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "HEADERS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    OUTGOINGNAME = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPISTEPID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HEADERS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HEADERS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HEADERS_MODULEAPISTEPS_MODULEAPISTEPID",
                        column: x => x.MODULEAPISTEPID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPISTEPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HEADERS_MODULES_MODULEID",
                        column: x => x.MODULEID,
                        principalSchema: "DBO",
                        principalTable: "MODULES",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPISTEPDATAMAPPING",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    MAPPINGAREA = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    CONTENTTYPE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    HEADERS = table.Column<string>(type: "NCLOB", nullable: true),
                    CONTENT = table.Column<string>(type: "NCLOB", nullable: true),
                    CONTENTARRAY = table.Column<string>(type: "NCLOB", nullable: true),
                    HTTPSTATUSCODE = table.Column<int>(type: "NUMBER(10)", maxLength: 20, nullable: true),
                    MODULEAPISTEPID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPISTEPDATAMAPPING", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPDATAMAPPING_MODULEAPISTEPS_MODULEAPISTEPID",
                        column: x => x.MODULEAPISTEPID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPISTEPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPISTEPDECISIONS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    INDEX = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    KIND = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: false),
                    PARAMETER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    PARAMTYPE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    CONDITION = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    VALUE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    GOTOINDEX = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    RESPONSE = table.Column<string>(type: "NCLOB", nullable: true),
                    HTTPSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CONTENTTYPE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    MODULEAPISTEPID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPISTEPDECISIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPDECISIONS_MODULEAPISTEPS_MODULEAPISTEPID",
                        column: x => x.MODULEAPISTEPID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPISTEPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPISTEPPROPMAPPINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    VALUEPLACE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    PROPNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    PROPVALUEPATHS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    CONTENTTYPE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    MODULEAPISTEPID = table.Column<string>(type: "NVARCHAR2(40)", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "0"),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPISTEPPROPMAPPINGS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPPROPMAPPINGS_MODULEAPISTEPS_MODULEAPISTEPID",
                        column: x => x.MODULEAPISTEPID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPISTEPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESSRULEMAPS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    GENERALERROR = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SPECIALERROR = table.Column<string>(type: "NCLOB", nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ISORIGINAL = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SUBSCRIPTIONAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    BUSINESSRULEID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false),
                    WEBSERVICEACCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESSRULEMAPS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEMAPS_BUSINESSRULES_BUSINESSRULEID",
                        column: x => x.BUSINESSRULEID,
                        principalSchema: "DBO",
                        principalTable: "BUSINESSRULES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEMAPS_MODULEAPIS_MODULEAPIID",
                        column: x => x.MODULEAPIID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BUSINESSRULEMAPS_SUBSCRIPTIONAPIS_SUBSCRIPTIONAPIID",
                        column: x => x.SUBSCRIPTIONAPIID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INVOICEITEMS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    INVOICEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SUBSCRIPTIONAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FROMDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TODATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PRICE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INVOICEITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_INVOICEITEMS_INVOICES_INVOICEID",
                        column: x => x.INVOICEID,
                        principalSchema: "DBO",
                        principalTable: "INVOICES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_INVOICEITEMS_SUBSCRIPTIONAPIS_SUBSCRIPTIONAPIID",
                        column: x => x.SUBSCRIPTIONAPIID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "REQUESTLOGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    SUBSCRIPTIONAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    RESPONSEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    REQUESTURL = table.Column<string>(type: "NCLOB", nullable: true),
                    REQUESTDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ESBREQUESTZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    REQUESTIP = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    TOTALRESPONSETIME = table.Column<double>(type: "BINARY_DOUBLE", nullable: true),
                    ESBRESPONSETIMES = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    PROXYRESPONSETIMES = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ISSUCCESSSTATUSCODE = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    HTTPSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    FROMCACHE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValue: false),
                    HTTPREQUESTCALLTYPE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    RESPONSERSCODE = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REQUESTLOGS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_REQUESTLOGS_SUBSCRIPTIONAPIS_SUBSCRIPTIONAPIID",
                        column: x => x.SUBSCRIPTIONAPIID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SUBSCRIPTIONAPIPRICES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SUBSCRIPTIONAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FROMDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    PRICE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBSCRIPTIONAPIPRICES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONAPIPRICES_SUBSCRIPTIONAPIS_SUBSCRIPTIONAPIID",
                        column: x => x.SUBSCRIPTIONAPIID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONAPIS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SUBSCRIPTIONAPIRULES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SUBSCRIPTIONAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CALLSCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    PERIODTYPE = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "LOCALTIMESTAMP"),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBSCRIPTIONAPIRULES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SUBSCRIPTIONAPIRULES_SUBSCRIPTIONAPIS_SUBSCRIPTIONAPIID",
                        column: x => x.SUBSCRIPTIONAPIID,
                        principalSchema: "DBO",
                        principalTable: "SUBSCRIPTIONAPIS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "STATICHEADER",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VALUE = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STATICHEADER", x => x.ID);
                    table.ForeignKey(
                        name: "FK_STATICHEADER_HEADERS_ID",
                        column: x => x.ID,
                        principalSchema: "DBO",
                        principalTable: "HEADERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SYSTEMHEADER",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SYSTEMHEADERTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYSTEMHEADER", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SYSTEMHEADER_HEADERS_ID",
                        column: x => x.ID,
                        principalSchema: "DBO",
                        principalTable: "HEADERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TRANSFORMHEADER",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INCOMINGNAME = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    HEADERTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSFORMHEADER", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TRANSFORMHEADER_HEADERS_ID",
                        column: x => x.ID,
                        principalSchema: "DBO",
                        principalTable: "HEADERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppSetting_Key",
                schema: "DBO",
                table: "APPSETTINGS",
                column: "KEY",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEITEMS_BRTPROPID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                column: "BRTPROPID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEITEMS_BRTPROPOPERATORID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                column: "BRTPROPOPERATORID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEITEMS_BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEITEMS",
                column: "BUSINESSRULEID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEMAPS_BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                column: "BUSINESSRULEID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEMAPS_MODULEAPIID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEMAPS_SUBSCRIPTIONAPIID",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                column: "SUBSCRIPTIONAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleModuleApiSubApiMap_IsActive",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                column: "ISACTIVE");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleModuleApiSubApiMap_IsOriginal",
                schema: "DBO",
                table: "BUSINESSRULEMAPS",
                column: "ISORIGINAL");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleOutputType_IsBlackList",
                schema: "DBO",
                table: "BUSINESSRULEOUTPUTTYPES",
                column: "ISBLACKLIST");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULEOUTPUTTYPES_BUSINESSRULEID",
                schema: "DBO",
                table: "BUSINESSRULEOUTPUTTYPES",
                column: "BUSINESSRULEID");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRule_IsActive",
                schema: "DBO",
                table: "BUSINESSRULES",
                column: "ISACTIVE");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULES_BUSINESSRULETEMPLATEID",
                schema: "DBO",
                table: "BUSINESSRULES",
                column: "BUSINESSRULETEMPLATEID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEMEDIATORS_BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                column: "BRTID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEMEDIATORS_MEDIATORID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEMEDIATORS",
                column: "MEDIATORID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEPROPOPERATORS_PROPTYPEID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPOPERATORS",
                column: "PROPTYPEID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEPROPS_BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                column: "BRTID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEPROPS_PROPTYPEID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPS",
                column: "PROPTYPEID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEPROPTYPEMAPS_BRTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                column: "BRTID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESSRULETEMPLATEPROPTYPEMAPS_BRTPTID",
                schema: "DBO",
                table: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                column: "BRTPTID");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTACCOUNTS_ACCOUNTNO",
                schema: "DBO",
                table: "CLIENTACCOUNTS",
                column: "ACCOUNTNO");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTACCOUNTS_CLIENTID",
                schema: "DBO",
                table: "CLIENTACCOUNTS",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTBUSINESSRULEACCESSES_CHILDID",
                schema: "DBO",
                table: "CLIENTBUSINESSRULEACCESSES",
                column: "CHILDID");

            migrationBuilder.CreateIndex(
                name: "IX_ClientIp_IpAddress",
                schema: "DBO",
                table: "CLIENTIPS",
                column: "IPADDRESS");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTIPS_CLIENTID",
                schema: "DBO",
                table: "CLIENTIPS",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTS_APIKEY",
                schema: "DBO",
                table: "CLIENTS",
                column: "APIKEY",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTS_CUSTOMERID",
                schema: "DBO",
                table: "CLIENTS",
                column: "CUSTOMERID");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTS_ENABLED",
                schema: "DBO",
                table: "CLIENTS",
                column: "ENABLED");

            migrationBuilder.CreateIndex(
                name: "IX_EVENTBUSTOPICMODULEAPIS_EVENTBUSTOPICID_MODULEAPIID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                columns: new[] { "EVENTBUSTOPICID", "MODULEAPIID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EVENTBUSTOPICMODULEAPIS_MODULEAPIID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_EVENTBUSTOPICMODULEAPIS_WRAPPERMEDIATORID",
                schema: "DBO",
                table: "EVENTBUSTOPICMODULEAPIS",
                column: "WRAPPERMEDIATORID");

            migrationBuilder.CreateIndex(
                name: "IX_EXECUTORZONES_QUEUENAME",
                schema: "DBO",
                table: "EXECUTORZONES",
                column: "QUEUENAME");

            migrationBuilder.CreateIndex(
                name: "IX_FILES_PATH_FILENAME_VERSIONFILE",
                schema: "DBO",
                table: "FILES",
                columns: new[] { "PATH", "FILENAME", "VERSIONFILE" },
                unique: true,
                filter: "\"PATH\" IS NOT NULL AND \"FILENAME\" IS NOT NULL AND \"VERSIONFILE\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiId",
                schema: "DBO",
                table: "HEADERS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiStepId",
                schema: "DBO",
                table: "HEADERS",
                column: "MODULEAPISTEPID");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleId",
                schema: "DBO",
                table: "HEADERS",
                column: "MODULEID");

            migrationBuilder.CreateIndex(
                name: "IX_INVOICEITEMS_INVOICEID",
                schema: "DBO",
                table: "INVOICEITEMS",
                column: "INVOICEID");

            migrationBuilder.CreateIndex(
                name: "IX_INVOICEITEMS_SUBSCRIPTIONAPIID",
                schema: "DBO",
                table: "INVOICEITEMS",
                column: "SUBSCRIPTIONAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_INVOICES_CLIENTID",
                schema: "DBO",
                table: "INVOICES",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_MEDIATORREGEXES_MEDIATOR_ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                column: "MEDIATOR_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MEDIATORREGEXES_REGEXROLL_ID",
                schema: "DBO",
                table: "MEDIATORREGEXES",
                column: "REGEXROLL_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MEDIATORS_REQUESTENDPOINT_ID",
                schema: "DBO",
                table: "MEDIATORS",
                column: "REQUESTENDPOINT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIAPPSETTINGS_MODULEAPIID",
                schema: "DBO",
                table: "MODULEAPIAPPSETTINGS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPICACHEITEMS_MODULEAPIID",
                schema: "DBO",
                table: "MODULEAPICACHEITEMS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiInputOutputType_IsActive",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                column: "ISACTIVE");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiInputOutputType_IsOutput",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                column: "ISOUTPUT");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIINPUTOUTPUTTYPES_BANKID",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                column: "BANKID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIINPUTOUTPUTTYPES_MODULEAPIID",
                schema: "DBO",
                table: "MODULEAPIINPUTOUTPUTTYPES",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIPROPS_MODULEAPIID",
                schema: "DBO",
                table: "MODULEAPIPROPS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIREGEXES_MODULEAPI_ID",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                column: "MODULEAPI_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIREGEXES_REGEXROLL_ID",
                schema: "DBO",
                table: "MODULEAPIREGEXES",
                column: "REGEXROLL_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleId_ApiUrl_MethodType_SoapAction",
                schema: "DBO",
                table: "MODULEAPIS",
                columns: new[] { "MODULEID", "APIURL", "METHODTYPE", "SOAPACTION" },
                unique: true,
                filter: "\"APIURL\" IS NOT NULL AND \"SOAPACTION\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleId_OperationId_SoapAction",
                schema: "DBO",
                table: "MODULEAPIS",
                columns: new[] { "MODULEID", "OPERATIONID", "SOAPACTION" },
                unique: true,
                filter: "\"OPERATIONID\" IS NOT NULL AND \"SOAPACTION\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPDATAMAPPING_MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPDATAMAPPING",
                column: "MODULEAPISTEPID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPDECISIONS_MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPDECISIONS",
                column: "MODULEAPISTEPID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPPROPMAPPINGS_MODULEAPISTEPID",
                schema: "DBO",
                table: "MODULEAPISTEPPROPMAPPINGS",
                column: "MODULEAPISTEPID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPS_MEDIATOR_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                column: "MEDIATOR_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPS_MODULEAPI_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                column: "MODULEAPI_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPS_REQUESTENDPOINT_ID",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                column: "REQUESTENDPOINT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULEENDPOINTS_MODULEID",
                schema: "DBO",
                table: "MODULEENDPOINTS",
                column: "MODULEID");

            migrationBuilder.CreateIndex(
                name: "IX_MODULES_MODULESECTION",
                schema: "DBO",
                table: "MODULES",
                column: "MODULESECTION",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestCache_CacheKey",
                schema: "DBO",
                table: "REQUESTCACHES",
                column: "CACHEKEY");

            migrationBuilder.CreateIndex(
                name: "IX_RequestCache_ExpireDateTime",
                schema: "DBO",
                table: "REQUESTCACHES",
                column: "EXPIREDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ClientId",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_FromCache",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "FROMCACHE");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_HttpStatusCode",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "HTTPSTATUSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_IsSuccessStatusCode",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "ISSUCCESSSTATUSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ModuleApiId",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ModuleId",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "MODULEID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_RequestDateTime",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "REQUESTDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_RequestId",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ResponseDateTime",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "RESPONSEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_SubscriptionApiId",
                schema: "DBO",
                table: "REQUESTLOGS",
                column: "SUBSCRIPTIONAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLogs_ApiIdReqDate",
                schema: "DBO",
                table: "REQUESTLOGS",
                columns: new[] { "REQUESTDATETIME", "MODULEAPIID" });

            migrationBuilder.CreateIndex(
                name: "IX_ResultMessages_Title",
                schema: "DBO",
                table: "RESULTMESSAGES",
                column: "TITLE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SCOPEMODULEAPIS_MODULEAPIID",
                schema: "DBO",
                table: "SCOPEMODULEAPIS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_SCOPEMODULEAPIS_SCOPEID",
                schema: "DBO",
                table: "SCOPEMODULEAPIS",
                column: "SCOPEID");

            migrationBuilder.CreateIndex(
                name: "IX_SMSNOTIFSTATUS_CLIENTID",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_SMSNOTIFSTATUS_MOBILENUMBER",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                column: "MOBILENUMBER",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SMSNOTIFSTATUS_REQUESTID",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_SMSNOTIFSTATUS_ZONE",
                schema: "DBO",
                table: "SMSNOTIFSTATUS",
                column: "ZONE");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRoute_ModuleApiId",
                schema: "DBO",
                table: "SOAPMODULEAPIREPLACEITEMS",
                columns: new[] { "ITEMROUTE", "MODULEAPIID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SOAPMODULEAPIREPLACEITEMS_MODULEAPIID",
                schema: "DBO",
                table: "SOAPMODULEAPIREPLACEITEMS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_STATICVALUES_CLIENTID",
                schema: "DBO",
                table: "STATICVALUES",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_STATICVALUES_MODULEAPIID",
                schema: "DBO",
                table: "STATICVALUES",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_STATICVALUES_MODULEID",
                schema: "DBO",
                table: "STATICVALUES",
                column: "MODULEID");

            migrationBuilder.CreateIndex(
                name: "IX_STATICVALUES_SUBSCRIPTIONID",
                schema: "DBO",
                table: "STATICVALUES",
                column: "SUBSCRIPTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionApiId_FromDate",
                schema: "DBO",
                table: "SUBSCRIPTIONAPIPRICES",
                columns: new[] { "SUBSCRIPTIONAPIID", "FROMDATE" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionApiActionId_PeriodType",
                schema: "DBO",
                table: "SUBSCRIPTIONAPIRULES",
                columns: new[] { "SUBSCRIPTIONAPIID", "PERIODTYPE" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SUBSCRIPTIONAPIS_MODULEAPIID",
                schema: "DBO",
                table: "SUBSCRIPTIONAPIS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionId_ApiActionId",
                schema: "DBO",
                table: "SUBSCRIPTIONAPIS",
                columns: new[] { "SUBSCRIPTIONID", "MODULEAPIID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SUBSCRIPTIONENDPOINTS_MODULEENDPOINTID",
                schema: "DBO",
                table: "SUBSCRIPTIONENDPOINTS",
                column: "MODULEENDPOINTID");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionId_ApiEndpointId",
                schema: "DBO",
                table: "SUBSCRIPTIONENDPOINTS",
                columns: new[] { "SUBSCRIPTIONID", "MODULEENDPOINTID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SUBSCRIPTIONIPLIMITATIONS_SUBSCRIPTIONID",
                schema: "DBO",
                table: "SUBSCRIPTIONIPLIMITATIONS",
                column: "SUBSCRIPTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ClientId_ApiId",
                schema: "DBO",
                table: "SUBSCRIPTIONS",
                columns: new[] { "CLIENTID", "MODULEID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SUBSCRIPTIONS_MODULEID",
                schema: "DBO",
                table: "SUBSCRIPTIONS",
                column: "MODULEID");

            migrationBuilder.CreateIndex(
                name: "IX_THIRDPARTYMSGMAPPINGS_IPGRSCODE",
                schema: "DBO",
                table: "THIRDPARTYMSGMAPPINGS",
                column: "IPGRSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceNumber_TransactionDate_ClientId",
                schema: "DBO",
                table: "TRANSACTIONMAPPINGS",
                columns: new[] { "SEQUENCENUMBER", "TRANSACTIONDATE", "CLIENTID", "INTERNALREFNUMBER", "INTERNALSEQUENCECOUNTER" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_CorrelationId",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                column: "CORRELATIONID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_ExecuterZone",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                column: "EXECUTERZONE");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_InsertDate",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_RequestId",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_TransactionId",
                schema: "DBO",
                table: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                column: "TRANSACTIONID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AMQUEUES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULEITEMS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULEMAPS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULEOUTPUTTYPES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULETEMPLATEMEDIATORS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULETEMPLATEPROPTYPEMAPS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CIRCUITBREAKESTATECHANGEHISTORYS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CLIENTACCOUNTS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CLIENTBUSINESSRULEACCESSES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CLIENTINFOACCESSES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CLIENTINFOSERVICEMAPPINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CLIENTIPS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CURRENTCIRCUITBREAKERSTATES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "EVENTBUSTOPICMODULEAPIS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "EXECUTORZONES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "FILES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "HISTORIES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "INVOICEITEMS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MEDIATORREGEXES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPIAPPSETTINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPICACHEITEMS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPIINPUTOUTPUTTYPES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPIPROPS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPIREGEXES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPISTEPDATAMAPPING",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPISTEPDECISIONS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPISTEPPROPMAPPINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "REFERENCENUMBERS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "REQUESTCACHES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "REQUESTLOGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SCOPEMODULEAPIS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SMSNOTIFSTATUS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SOAPMODULEAPIREPLACEITEMS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "STATICHEADER",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "STATICVALUES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SUBSCRIPTIONAPIPRICES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SUBSCRIPTIONAPIRULES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SUBSCRIPTIONENDPOINTS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SUBSCRIPTIONIPLIMITATIONS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SYSTEMHEADER",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SYSTEMSETTINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "THIRDPARTYMSGMAPPINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "THROTTLES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "TRANSACTIONID",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "TRANSACTIONMAPPINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "TRANSACTIONSFAILEDTOPROCESSOVERQUEUES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "TRANSFORMHEADER",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULETEMPLATEPROPOPERATORS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULETEMPLATEPROPS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "EVENTBUSTOPICS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "INVOICES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "APPSETTINGS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BANKS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "REGEXROLLS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SCOPES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SUBSCRIPTIONAPIS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEENDPOINTS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "RESULTMESSAGES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "HEADERS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULETEMPLATEPROPTYPES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "BUSINESSRULETEMPLATES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "SUBSCRIPTIONS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPISTEPS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CLIENTS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MEDIATORS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPIS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "CUSTOMERS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "REQUESTENDPOINTS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULES",
                schema: "DBO");
        }
    }
}
