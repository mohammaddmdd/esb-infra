using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "DBO");

            migrationBuilder.EnsureSchema(
                name: "TRANSACTION");

            migrationBuilder.CreateTable(
                name: "ARDPAYMENTINVOICES",
                schema: "DBO",
                columns: table => new
                {
                    INVOICEID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    EXPIRATIONTIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    CLIENTTIMESTAMP = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REDIRECTADDRESS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SRCACCNO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTACCLIST = table.Column<string>(type: "NCLOB", nullable: true),
                    ESCROWACCNO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SECONDPAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    GATEMODE = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    BRANCHUSERNAME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSFERSTATE = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    DOCNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SECONDDOCNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TOKENID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    SOURCECOMMENT = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    ESCROWCOMMENT = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    TOKENEXPDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    EXPIRATIONMESSAGEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ARDPAYMENTINVOICES", x => x.INVOICEID);
                });

            migrationBuilder.CreateTable(
                name: "ASYNCREQUESTS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    TRACKERID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false),
                    TRANSACTIONIDS = table.Column<string>(type: "NCLOB", nullable: true),
                    STATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REGISTRATIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    LASTTRYTIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    COMPLETEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CALLBACKURL = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<byte>(type: "NUMBER(3)", nullable: true),
                    EXECUTORZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXTRYTIME = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ACCEPTABLERSCODES = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    ASYNCQADDRESS = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    QUEUEREQUEST = table.Column<string>(type: "NCLOB", nullable: true),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RETRYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASYNCREQUESTS", x => x.TRACKERID);
                });

            migrationBuilder.CreateTable(
                name: "BTMEXCEPTIONPOOLS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    BODY = table.Column<string>(type: "NCLOB", nullable: true),
                    PROPERTIES = table.Column<string>(type: "NCLOB", nullable: true),
                    CORRELATIONID = table.Column<string>(type: "NCLOB", nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BTMEXCEPTIONPOOLS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ENDPOINTREQUESTLOGS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    RESPONSEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ESBREQUESTZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    EXECUTORZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    HTTPSTATUSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    STEPID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true),
                    STEPINDEX = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULESECTION = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    OPERATIONID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ENDPOINTID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true),
                    ENDPOINTURL = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    INSERTEDDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.EndPointRequestLogs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "FAILEDREVERSEJOBINFOS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    RETRYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ESBREQUESTZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    REQUESTURL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    STATUS = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FAILEDREVERSEJOBINFOS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HEARTBEATS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    LASTHEARBEAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    NODEID = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    ROWVERSION = table.Column<byte[]>(type: "RAW(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HEARTBEATS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICATIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false),
                    NOTIFKIND = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    BODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RETRYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ACTIVATIONDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    EXPIRATIONMESSAGEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICATIONS", x => new { x.ID, x.NOTIFKIND });
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICATIONSTORIES",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    NOTIFKIND = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RETRYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    ACTIVATIONDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICATIONSTORIES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PROXYREVERSETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    REQUESTURL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    REQUESTZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROXYREVERSETRANSACTIONS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRANSACTIONIDS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSACTIONIDS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SKIPFAILEDREVERSE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    IRREVERSIBLE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    PAYMENTTIMEOUT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    REQUESTDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ESBREQUESTZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    ESBRESPONSETIMES = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PROXYRESPONSETIMES = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    REQUESTURL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    ESBRESPONSERSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    STATE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    UPDATEDDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    TRANSACTIONKINDSTEP = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TRANSACTIONKINDREVERSED = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    REVERSEDOBJECT = table.Column<string>(type: "NCLOB", nullable: true),
                    REUSEDCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ROWVERSION = table.Column<byte[]>(type: "RAW(50)", maxLength: 50, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSACTIONS", x => x.TRANSACTIONID);
                });

            migrationBuilder.CreateTable(
                name: "ARDPAYMENTINVOICEITEMS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    DESTINATIONACCOUNTNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    DESTINATIONCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ESCROWACCOUNTNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    ESCROWCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    PAYMENTID = table.Column<string>(type: "NCLOB", nullable: true),
                    INVOICEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ARDPAYMENTINVOICEITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ARDPAYMENTINVOICEITEMS_ARDPAYMENTINVOICES_INVOICEID",
                        column: x => x.INVOICEID,
                        principalSchema: "DBO",
                        principalTable: "ARDPAYMENTINVOICES",
                        principalColumn: "INVOICEID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ARDTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SOURCEACCOUNTNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TOKENID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    DOCNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TOTALAMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SECONDPAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DESTINATIONTRANSFERINFOLIST = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    ESCROWACCOUNTNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SECONDDOCNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BILLSERIALNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SECONDARYBILLSERIALNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    STATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ARDTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ARDTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ASSURANCEEDITTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    DIFFERENCEINSURANCEAMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    INSURANCEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    INSURANCEDEADLINE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    INSURANCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    INSURANCECOMPANY = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SERIAL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CUSTOMERACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CUSTOMERCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    INSURERSHARE = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    INSURERACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    INSURERCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    BANKSHARE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BANKACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BANKCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_ASSURANCEEDITTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ASSURANCEEDITTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ASSURANCETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    INSURANCEAMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    INSURANCEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    INSURANCEDEADLINE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    INSURANCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTEDINSURANCE = table.Column<string>(type: "NCLOB", nullable: true),
                    INSURANCECOMPANY = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SERIAL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CUSTOMERACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CUSTOMERCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    INSURERSHARE = table.Column<string>(type: "NCLOB", nullable: true),
                    INSURERCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    BANKSHARE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BANKCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    INSURERACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BANKACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSFERBILLNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_ASSURANCETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ASSURANCETRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BCPTOPUPTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    GUID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SENDER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    JWTTOKEN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PRODUCTID = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    OPERATORID = table.Column<int>(type: "NUMBER(10)", maxLength: 10, nullable: true),
                    PAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CHARGETYPE = table.Column<int>(type: "NUMBER(10)", maxLength: 10, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", maxLength: 50, nullable: true),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CHARGEMOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TOPUPTYPE = table.Column<int>(type: "NUMBER(10)", maxLength: 10, nullable: true),
                    TRACENO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REFERENCENO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REQUESTDATE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REQUESTTIME = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    TERMINALCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    RECEIVEDDT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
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
                    table.PrimaryKey("PK_BCPTOPUPTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BCPTOPUPTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BILLCHARGETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    PRODUCTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    GUID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    BRANCHINDEX = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REGIONINDEX = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REQUESTDATE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REQUESTTIME = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BILLID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PERIOD = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    ORGANIZATIONTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    FILENUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    COMPANYCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    PAN = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    REFERENCENO = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TRACENO = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RECEIVEDDT = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    JWTTOKEN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TERMINALID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RIAL = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_BILLCHARGETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BILLCHARGETRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BILLPAYMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MASKCARDNUMBER = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    HASHCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BILLIDENTIFICATIONARG = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PAYMENTIDENTIFICATIONARG = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DESTCOMMANDID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TERMINAL = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    MERCHANTCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TERMINALCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MOBILE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TRACK2 = table.Column<string>(type: "NCLOB", nullable: true),
                    PINBLOCK = table.Column<string>(type: "NCLOB", nullable: true),
                    APPNAME = table.Column<string>(type: "NCLOB", nullable: true),
                    ISUNDEFINEDBILL = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    SEQNUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    TRANSDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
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
                    table.PrimaryKey("PK_BILLPAYMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BILLPAYMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CANCELTRANSFERPAYATRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    ENDTOENDID = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CANCELTRANSFERPAYATRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CANCELTRANSFERPAYATRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHARGECARDTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MASKCARDNUMBER = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    HASHCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTCOMMANDID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TERMINAL = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    MERCHANTCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TERMINALCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    VOUCHERTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CARDAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    MOBILE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    SEQNUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SEQCOUNTER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    TRANSDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CARDPIN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CARDSERIAL = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CARDREALAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_CHARGECARDTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHARGECARDTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHARGETOPUPPAYMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MASKCARDNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    HASHCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    TERMINAL = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    MERCHANTCODE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TERMINALCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    PRODUCTCODE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CARDAMOUNT = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MOBILE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CARDHOLDERMOBILENO = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    APPNAME = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    CHARGECOMPANY = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    VERIFYINDEX = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SEQNUMBER = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    TRANSDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    UNQREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_CHARGETOPUPPAYMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHARGETOPUPPAYMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHARGINGTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SERIALNUM = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PIN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRACENO = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    REFERENCENO = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    RECEIVEDDT = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    GUID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PRODUCTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PRODUCTITEMS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    COMPANYCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CHARGECOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CHARGEAMT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    PAN = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    BRANCHINDEX = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REGIONINDEX = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REQUESTDATE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REQUESTTIME = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    JWTTOKEN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TERMINALID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_CHARGINGTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHARGINGTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHARITYPAYMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    GUID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SENDER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    JWTTOKEN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PRODUCTID = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", maxLength: 50, nullable: true),
                    PAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    COMPANYCODE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    REFERENCENO = table.Column<long>(type: "NUMBER(19)", maxLength: 50, nullable: true),
                    TRACENO = table.Column<long>(type: "NUMBER(19)", maxLength: 50, nullable: true),
                    REQUESTDATE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REQUESTTIME = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    RECEIVEDDT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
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
                    table.PrimaryKey("PK_CHARITYPAYMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHARITYPAYMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHEQUEWITHRAWTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SERI = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SERIAL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SAYADNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(20)", nullable: false),
                    CARRIERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CARRIERLASTNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CARRIERPOSTALCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    CURRENCYSWIFTCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    CARRIERNATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CREDITORDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    COMMITTEDDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CARRIERNATIONALITYISOCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    DOCUMENTCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    TYPEOFCREDITORCUSTOMER = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    CREDITORNATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CREDITORMOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CREDITORPOSTALCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    CARRIERADDRESS = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CARRIERMOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_CHEQUEWITHRAWTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CHEQUEWITHRAWTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "COMMISSIONTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    DOCUMENTITEMTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DOCUMENTITEMVALUE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    COMMISSIONCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RECEIVEORREVERSE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DOCUMENTNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_COMMISSIONTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_COMMISSIONTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CREATETOGRANTLOANTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CUSTOMERNUMBER = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    LOANTYPECODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    GRANTAMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    MANUALID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    GRANTDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_CREATETOGRANTLOANTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CREATETOGRANTLOANTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CURRENCYEXCHANGETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    EXCHANGETYPE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    RECEIVEDEXCHANGERATE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    PAYMENTEXCHANGERATE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    RECEIVEDCURRENCYAMOUNT = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    PAYMENTCURRENCYAMOUNT = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    SOURCERECEIVEDTYPE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    SOURCEPAYMENTTYPE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    SOURCERECEIVEDNUMBER = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    SOURCEPAYMENTNUMBER = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    BRANCHCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_CURRENCYEXCHANGETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CURRENCYEXCHANGETRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CYBERCARDTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_CYBERCARDTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CYBERCARDTRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DEPOSITSTATECHANGESTRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ORGANIZATION = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    LETTERNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PERSONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PERSONCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BLOCKAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    BLOCKEDAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    ACCOUNTNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DUEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BLOCKLETTERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    LETTERCAUSE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BLOCKTYPES = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BLOCKORUNBLOCKLETTERID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PORT = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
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
                    table.PrimaryKey("PK_DEPOSITSTATECHANGESTRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DEPOSITSTATECHANGESTRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DIRECTCHARGINGTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    GUID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    PRODUCTID = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    CHARGETYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TOPUPTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    PAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    NATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    COMPANYCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESC = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: true),
                    TRACENO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REFERENCENO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BRANCHINDEX = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REGIONINDEX = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REQUESTDATE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    REQUESTTIME = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    SENDER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RECEIVEDDT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    JWTTOKEN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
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
                    table.PrimaryKey("PK_DIRECTCHARGINGTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DIRECTCHARGINGTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FILETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    FILEUNIQUEIDENTIFIER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    TRANSFERMONEYBILLNUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SENDERDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SENDERCUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FILETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FILETRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SAFTEHREQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SIGNEDPDF = table.Column<string>(type: "NCLOB", nullable: true),
                    PAYMENTID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    CLIENTINFO = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    PROMISSORYID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    MULTISIGNEDPDF = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_FINALIZEPUBLISHPROMISSORYTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FINALIZEPUBLISHPROMISSORYTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GETFOLLOWCDTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    NATIONALCD = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    LEGALID = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    SHAHABCD = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    BANKCODE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ACCOUNTTYPE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    SHEBAID = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ACCOUNTNATURE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ACCOUNTSTATE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    OPENDATE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    DEPOSITTYPE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    FOLLOWCODEREQUEST = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    FOLLOWCODERESPONSE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_GETFOLLOWCDTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GETFOLLOWCDTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GROUPPAYMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    DATETIME = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    STATE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", nullable: true),
                    LINECOUNT = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TOTALAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TOTALCOMMISSIONACHAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TOTALCOMMISSIONSATNAAMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    ISVALIDCHECKSUM = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    PROGRESSSTATE = table.Column<int>(type: "NUMBER(10)", maxLength: 50, nullable: false),
                    SOURCEDEPOSIT = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    REFUNDDEPOSIT = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    DISCOUNTPERCENT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SOURCEDEPOSITCOMMISSION = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CHECKSUM = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORFILEPATH = table.Column<string>(type: "NCLOB", nullable: true),
                    DESTINATIONFILEPATH = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: true),
                    SOURCEFILEPATH = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: true),
                    FILESIZE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    ERRORFILESIZE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    CALLBACKURL = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_GROUPPAYMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GROUPPAYMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "INSTALLMENTPAYMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    SOURCEACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    EFFECTIVEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    FILENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TYPE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DOCUMENTNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TRACKERID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_INSTALLMENTPAYMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_INSTALLMENTPAYMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ISSUESECONDARYCARDTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    PERSIANNAME = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ENGLISHNAME = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ISSUEDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    EXPIREDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    NATIONALID = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    CARDNUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    BRANCHCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    BRANCHNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CARDGROUPNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    DOCNUMBERS = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    CRMNO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    MAKNACODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_ISSUESECONDARYCARDTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ISSUESECONDARYCARDTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ISSUETRANSACTION",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SOURCEACCOUNTNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DOCNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TOTALAMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SECONDPAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DESTINATIONTRANSFERINFOLIST = table.Column<string>(type: "NCLOB", nullable: true),
                    SECONDDOCNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BILLSERIALNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SECONDARYBILLSERIALNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BRANCH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_ISSUETRANSACTION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ISSUETRANSACTION_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PAYATRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSFERMONEYBILLNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ENDTOENDID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTINATIONIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    NATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SOURCEDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DEPOSITIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SPECIALNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    FULLNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ACCOUNTTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SHAPARAKTRACKINGNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SHAPARAKREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERROR = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ISAUTOVERIFY = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    STATUS = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", nullable: true),
                    ACTIVATIONDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ISDIRECTVERIFY = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    BRANCH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_PAYATRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PAYATRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    DESTCOMMANDID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CARDNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BILLIDENTIFICATIONARG = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PAYMENTIDENTIFICATIONARG = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TERMINAL = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", maxLength: 50, nullable: false),
                    SEQNUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFRENCENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    TRANSDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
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
                    table.PrimaryKey("PK_PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PINCHARGEPURCHASETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    REFERENCEID = table.Column<long>(type: "NUMBER(19)", maxLength: 50, nullable: false),
                    NATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    COUNT = table.Column<int>(type: "NUMBER(10)", maxLength: 10, nullable: false),
                    PRODUCTID = table.Column<int>(type: "NUMBER(10)", maxLength: 10, nullable: false),
                    USERTID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ECHARGEID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PINCHARGEPURCHASETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PINCHARGEPURCHASETRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PODTRANSFERMONEYTRANSACTRIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    SRCUSERID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    WALLET = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    TOOLCODE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    TOOLID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    COUNT = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    OTT = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ERRORCODE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TRANSFERTRANSACTIONID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    REQUESTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    TRANSFERDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    STATUS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    UNIQUEID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    TYPE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CANCELDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CURRENCYCODE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    WALLETCODE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    USERID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    USERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    USERSSOID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    USERSSOISSUERCODE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    PROFILEFIRSTNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PROFILELASTNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PROFILENICKNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PROFILEJOINDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    PROFILEUSERID = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    PROFILEUSERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PROFILESSOID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    PODDESCRIPTION = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_PODTRANSFERMONEYTRANSACTRIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PODTRANSFERMONEYTRANSACTRIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "POLPAYMENTORDERTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    IDENTIFIER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    IDENTIFIERTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    AMOUNT = table.Column<double>(type: "BINARY_DOUBLE", nullable: true),
                    DESTIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TERMINALTYPE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PURPOSECODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    WITHOUTINQUIRY = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    CREDITORFULLNAME = table.Column<string>(type: "NCLOB", nullable: true),
                    PAYMENTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    EFFECTIVEDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_POLPAYMENTORDERTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_POLPAYMENTORDERTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    SOURCEACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    EFFECTIVEDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    FILENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TYPE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ASSURANCESERIALS = table.Column<string>(type: "NVARCHAR2(1500)", maxLength: 1500, nullable: true),
                    USEDCOSTS = table.Column<string>(type: "NVARCHAR2(1500)", maxLength: 1500, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
                    LOCATION = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_RECEIVEPODINSTALLMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RECEIVEPODINSTALLMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "REVERSEJOBINFOS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    RETRYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ESBREQUESTZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    REQUESTURL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    EXPIRATIONMESSAGEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REVERSEJOBINFOS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_REVERSEJOBINFOS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SATNAB2BTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MONEYSOURCEACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTBANKCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    TRANSACTIONNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BRANCH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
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
                    table.PrimaryKey("PK_SATNAB2BTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SATNAB2BTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SATNAB2CTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DETAILTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SOURCEACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    RECIEVERNAMEORCOMPANYTYPE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    RECIEVERFAMILYNAMEORCOMPANYNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    DESTINATIONIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    INSTRUCTIONID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    RECIEVERNATIONALCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    USERREFERENCENUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    STATUS = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONCHANNEL = table.Column<string>(type: "NCLOB", nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BRANCH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TRANSACTIONNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_SATNAB2CTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SATNAB2CTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SATNATRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CUSTOMERNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTINATIONIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    NATIONALCODE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SOURCEDEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DEPOSITIBAN = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SPECIALNUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    FULLNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ACCOUNTTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DESTACCOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    USERREFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ISAUTOVERIFY = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ACTIVATIONDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ISDIRECTVERIFY = table.Column<bool>(type: "NUMBER(1)", nullable: true),
                    BRANCH = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    METADATA = table.Column<string>(type: "NCLOB", nullable: true),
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
                    table.PrimaryKey("PK_SATNATRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SATNATRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SCOREUSAGETRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    TRANSACTIONCODE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    FROMDATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TODATE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    DEPOSITNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    FILENUMBER = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SCORE = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_SCOREUSAGETRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SCOREUSAGETRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "THIRDPARTYPAYMENTTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    MERCHANTCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    TERMINALCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MASKCARDNUMBER = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    HASHCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    ENCRYPTCARDNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false),
                    COMPANY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    COMPANYNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    TERMINAL = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    APPNAME = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    CARDHOLDERMOBILENO = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NCLOB", nullable: true),
                    SEQNUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    TRANSDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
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
                    table.PrimaryKey("PK_THIRDPARTYPAYMENTTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_THIRDPARTYPAYMENTTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TOPUPTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    REFILLTRANSACTIONID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    AMOUNT = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    MOBILENUMBER = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TRANSACTIONDATE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    CHARGETYPE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    TERMINALNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ECHARGEID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    USERTID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    REFERENCEID = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_TOPUPTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TOPUPTRANSACTIONS_TRANSACTION_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TRANSFERCARDTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    CARDHOLDERNAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ENCRYPTSOURCEPAN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    HASHSOURCEPAN = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    MASKSOURCEPAN = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    MASKDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    ENCRYPTDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    HASHDESTINATIONPAN = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    SECURITYCONTROL = table.Column<string>(type: "NVARCHAR2(5)", maxLength: 5, nullable: true),
                    SPECIALNUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    CLIENTIP = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    MERCHANTID = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                    TERMID = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    TERMINALTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    SHAPARAKTID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    SEQNUMBER = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    APPROVALCODE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    ADDITIONALRESPONSEDATA = table.Column<string>(type: "NCLOB", nullable: true),
                    SECURITYFACTOR = table.Column<string>(type: "NCLOB", nullable: true),
                    TRANSACTIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    REGISTRATIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ERROR = table.Column<string>(type: "NCLOB", nullable: true),
                    AUTOVERIFY = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ISSHAPARAK = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    SOURCEBIN = table.Column<string>(type: "NVARCHAR2(6)", maxLength: 6, nullable: true),
                    CARDID = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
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
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSFERCARDTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TRANSFERCARDTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ARDTRANSACTIONITEMS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    DESTINATIONACCOUNTNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    DESTINATIONCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ESCROWACCOUNTNUMBER = table.Column<string>(type: "NCLOB", nullable: true),
                    ESCROWCOMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    PAYMENTID = table.Column<string>(type: "NCLOB", nullable: true),
                    ARDTRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ARDTRANSACTIONITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ARDTRANSACTIONITEMS_ARDTRANSACTIONS_ARDTRANSACTIONID",
                        column: x => x.ARDTRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "ARDTRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ISSUETRANSACTIONDETAILS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    ISDEPTOR = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    ACCOUNTNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BRANCHCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    AMOUNT = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    COMMENT = table.Column<string>(type: "NCLOB", nullable: true),
                    DOCUMENTITEMTYPE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    BILLNUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ISSUETRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueTransactionDetail", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ISSUETRANSACTIONDETAILS_ISSUETRANSACTION_ISSUETRANSACTIONID",
                        column: x => x.ISSUETRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "ISSUETRANSACTION",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PINCHARGEVOUCHERS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "1, 1"),
                    PIN = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    SERIAL = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    PINCHARGEPURCHASETRANSACTIONID = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PinChargeVoucher", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PINCHARGEVOUCHERS_PINCHARGEPURCHASETRANSACTIONS_PINCHARGEPURCHASETRANSACTIONID",
                        column: x => x.PINCHARGEPURCHASETRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "PINCHARGEPURCHASETRANSACTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ARDPAYMENTINVOICEITEMS_INVOICEID",
                schema: "DBO",
                table: "ARDPAYMENTINVOICEITEMS",
                column: "INVOICEID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoice_TokenId",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                column: "TOKENID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoice_TransactionId",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdPaymentInvoice_TransferState",
                schema: "DBO",
                table: "ARDPAYMENTINVOICES",
                column: "TRANSFERSTATE");

            migrationBuilder.CreateIndex(
                name: "IX_ARDTRANSACTIONITEMS_ARDTRANSACTIONID",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONITEMS",
                column: "ARDTRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_RequestId",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_State",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "STATE");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_TokenId",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "TOKENID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "ARDTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_RequestId",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_Serial",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "SERIAL",
                filter: "[Serial] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "ASSURANCEEDITTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_RequestId",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_Serial",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "SERIAL",
                filter: "[Serial] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "ASSURANCETRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_ClientId",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_CompleteDate",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                column: "COMPLETEDATE");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_ModuleApiId",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_RegistrationDate",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                column: "REGISTRATIONDATE");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_RequestId",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                column: "REQUESTID",
                unique: true,
                filter: "\"REQUESTID\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_State",
                schema: "TRANSACTION",
                table: "ASYNCREQUESTS",
                column: "STATE");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_RequestId",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "BCPTOPUPTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_BillId",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "BILLID",
                filter: "[BillId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_Guid",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "GUID",
                filter: "[Guid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_PaymentId",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "PAYMENTID",
                filter: "[PaymentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_ReferenceNo",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "REFERENCENO",
                filter: "[ReferenceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_RequestId",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_TraceNo",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "TRACENO",
                filter: "[TraceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "BILLCHARGETRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_DestCommandID",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "DESTCOMMANDID");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_RequestId",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_RsCode",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_SeqNumber",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "SEQNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionDate",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "TRANSACTIONDATE");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_BillPaymentTransaction_TransDate",
                schema: "TRANSACTION",
                table: "BILLPAYMENTTRANSACTIONS",
                column: "TRANSDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_RsCode",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransferPayaTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CANCELTRANSFERPAYATRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_RsCode",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_SeqNumber",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "SEQNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_TransactionDate",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "TRANSACTIONDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeCardTransaction_TransDate",
                schema: "TRANSACTION",
                table: "CHARGECARDTRANSACTIONS",
                column: "TRANSDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_RsCode",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_SeqNumber",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "SEQNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_TransDate",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "TRANSDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTopupPaymentTransaction_UnqReferenceNumber",
                schema: "TRANSACTION",
                table: "CHARGETOPUPPAYMENTTRANSACTIONS",
                column: "UNQREFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_Guid",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "GUID",
                filter: "[Guid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_ProductItems",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "PRODUCTITEMS",
                filter: "[ProductItems] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_ReferenceNo",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "REFERENCENO",
                filter: "[ReferenceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_TraceNo",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "TRACENO",
                filter: "[TraceNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CHARGINGTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CharityPaymentTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CharityPaymentTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CharityPaymentTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CharityPaymentTransactions_RequestId",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CharityPaymentTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CharityPaymentTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "CHARITYPAYMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_TransactionCode",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "TRANSACTIONCODE",
                filter: "[TransactionCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ChequeWithrawTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CHEQUEWITHRAWTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_RequestId",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_RequestId",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "CREATETOGRANTLOANTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_RequestId",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_RsCode",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyExchangeTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "CURRENCYEXCHANGETRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_RequestId",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CyberCardTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "CYBERCARDTRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_RequestId",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "DEPOSITSTATECHANGESTRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_RequestId",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "DIRECTCHARGINGTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_ClientId",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_HttpStatusCode",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                column: "HTTPSTATUSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_ModuleApiId",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_RequestId",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_ResponseDateTime",
                schema: "TRANSACTION",
                table: "ENDPOINTREQUESTLOGS",
                column: "RESPONSEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_InsertDate",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_ModuleApiId",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "MODULEAPIID",
                filter: "[ModuleApiId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_ModuleId",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "MODULEID",
                filter: "[ModuleId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_RequestId",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_RetryCount",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "RETRYCOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_Status",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "STATUS");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_TransactionId",
                schema: "TRANSACTION",
                table: "FAILEDREVERSEJOBINFOS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_FileUniqueIdentifier",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "FILEUNIQUEIDENTIFIER");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_RequestId",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_TransactionCode",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "TRANSACTIONCODE");

            migrationBuilder.CreateIndex(
                name: "IX_FileTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "FILETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_PaymentId",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "PAYMENTID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_PromissoryId",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "PROMISSORYID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_RequestId",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_RsCode",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_SaftehRequestId",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "SAFTEHREQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_RequestId",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_RsCode",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "GETFOLLOWCDTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_RequestId",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_GroupPaymentTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_RequestId",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentPaymentTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "INSTALLMENTPAYMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_BaseDateTime",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_CardNumber",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "CARDNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_DepositNumber",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "DEPOSITNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_InsertDate",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_IsSuccess",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_RequestId",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_TransactionId",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCard_TransactionType",
                schema: "TRANSACTION",
                table: "ISSUESECONDARYCARDTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_BillSerialNumber",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "BILLSERIALNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_RequestId",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTION",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_AccountNumber",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                column: "ACCOUNTNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_BaseDateTime",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_BranchCode",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                column: "BRANCHCODE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_DocumentItemType",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                column: "DOCUMENTITEMTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_InsertDate",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_IssueTransactionId",
                schema: "TRANSACTION",
                table: "ISSUETRANSACTIONDETAILS",
                column: "ISSUETRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_ActivationDateTime",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                column: "ACTIVATIONDATETIME",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_InsertDate",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_NotifKind",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                column: "NOTIFKIND");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_RequestId",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_RetryCount",
                schema: "TRANSACTION",
                table: "NOTIFICATIONS",
                column: "RETRYCOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_ActivationDateTime",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                column: "ACTIVATIONDATETIME",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_BaseDateTime",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_InsertDate",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_NotifKind",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                column: "NOTIFKIND");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_RequestId",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationStory_RetryCount",
                schema: "TRANSACTION",
                table: "NOTIFICATIONSTORIES",
                column: "RETRYCOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_ActivationDateTime",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "ACTIVATIONDATETIME",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_RequestId",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAndIssueThirdPartyInsuranceTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_ReferenceId",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "REFERENCEID");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargePurchaseTransaction_UserTid",
                schema: "TRANSACTION",
                table: "PINCHARGEPURCHASETRANSACTIONS",
                column: "USERTID");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_BaseDateTime",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PinChargeVoucher_InsertDate",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PINCHARGEVOUCHERS_PINCHARGEPURCHASETRANSACTIONID",
                schema: "TRANSACTION",
                table: "PINCHARGEVOUCHERS",
                column: "PINCHARGEPURCHASETRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_Amount",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "AMOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_BaseDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_CreateDateTime",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_InsertDate",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_IsSuccess",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_ReferenceNumber",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_RequestId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_SrcUserId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "SRCUSERID");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_UniqueId",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "UNIQUEID");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_RequestId",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PolPaymentOrderTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "POLPAYMENTORDERTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyReverseTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyReverseTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyReverseTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PROXYREVERSETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePodInstallmentTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePodInstallmentTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePodInstallmentTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePodInstallmentTransaction_RequestId",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePodInstallmentTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePodInstallmentTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_InsertDate",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_ModuleApiId",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                column: "MODULEAPIID",
                filter: "[ModuleApiId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_ModuleId",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                column: "MODULEID",
                filter: "[ModuleId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_RequestId",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_RetryCount",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                column: "RETRYCOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_ReverseJobInfo_TransactionId",
                schema: "TRANSACTION",
                table: "REVERSEJOBINFOS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_CSatnaB2BTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_RequestId",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2BTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_CSatnaB2CTransactions_InsertDate",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_BaseDateTime",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_IsSuccess",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_RequestId",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_TransactionId",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_TransactionType",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_ActivationDateTime",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "ACTIVATIONDATETIME",
                filter: "[ActivationDateTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_RequestId",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_RequestId",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_RsCode",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreUsageTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "SCOREUSAGETRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_RequestId",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_RsCode",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_SeqNumber",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "SEQNUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_TransactionDate",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "TRANSACTIONDATE");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyPaymentTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "THIRDPARTYPAYMENTTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_ReferenceId",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "REFERENCEID");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_RequestId",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_TopUpTransaction_UserTid",
                schema: "TRANSACTION",
                table: "TOPUPTRANSACTIONS",
                column: "USERTID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionId_InsertDate",
                schema: "TRANSACTION",
                table: "TRANSACTIONIDS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_EsbResponseRsCode",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "ESBRESPONSERSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_InsertDate",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ModuleApiId",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "MODULEAPIID",
                filter: "[ModuleApiId] Is NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ModuleId",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "MODULEID",
                filter: "[ModuleId] Is NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_RequestDateTime",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "REQUESTDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_RequestId",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_State",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "STATE");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_UpdatedDateTime",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "UPDATEDDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_ApprovalCode",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "APPROVALCODE");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_AutoVerify",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "AUTOVERIFY");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_CardId",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "CARDID");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_IsShaparak",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "ISSHAPARAK");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_ReferenceNumber",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "REFERENCENUMBER");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_RegistrationDate",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "REGISTRATIONDATE");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_RequestId",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_SourceBin",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "SOURCEBIN");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_TRANSFERCARDTRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "TRANSFERCARDTRANSACTIONS",
                column: "TRANSACTIONID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ARDPAYMENTINVOICEITEMS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "ARDTRANSACTIONITEMS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ASSURANCEEDITTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ASSURANCETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ASYNCREQUESTS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "BCPTOPUPTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "BILLCHARGETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "BILLPAYMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "BTMEXCEPTIONPOOLS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CANCELTRANSFERPAYATRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHARGECARDTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHARGETOPUPPAYMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHARGINGTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHARITYPAYMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CHEQUEWITHRAWTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "COMMISSIONTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CREATETOGRANTLOANTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CURRENCYEXCHANGETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "CYBERCARDTRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "DEPOSITSTATECHANGESTRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "DIRECTCHARGINGTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ENDPOINTREQUESTLOGS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "FAILEDREVERSEJOBINFOS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "FILETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "FINALIZEPUBLISHPROMISSORYTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "GETFOLLOWCDTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "GROUPPAYMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "HEARTBEATS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "INSTALLMENTPAYMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ISSUESECONDARYCARDTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ISSUETRANSACTIONDETAILS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "NOTIFICATIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "NOTIFICATIONSTORIES",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PAYATRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PINCHARGEVOUCHERS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PODTRANSFERMONEYTRANSACTRIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "POLPAYMENTORDERTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PROXYREVERSETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "RECEIVEPODINSTALLMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "REVERSEJOBINFOS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "SATNAB2BTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "SATNAB2CTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "SATNATRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "SCOREUSAGETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "THIRDPARTYPAYMENTTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "TOPUPTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "TRANSACTIONIDS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "TRANSFERCARDTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ARDPAYMENTINVOICES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "ARDTRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ISSUETRANSACTION",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "PINCHARGEPURCHASETRANSACTIONS",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "TRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}
