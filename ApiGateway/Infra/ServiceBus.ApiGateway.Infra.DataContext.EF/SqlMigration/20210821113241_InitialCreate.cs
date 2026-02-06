using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArdPaymentInvoice",
                columns: table => new
                {
                    InvoiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    ClientTimeStamp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RedirectAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SrcAccNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DestAccList = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    EscrowAccNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SecondPaymentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GateMode = table.Column<short>(type: "smallint", nullable: false),
                    BranchUserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransferState = table.Column<short>(type: "smallint", nullable: false),
                    DocNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SecondDocNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TokenId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SourceComment = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EscrowComment = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArdPaymentInvoice", x => x.InvoiceId);
                });

            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.Banks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleTemplatePropTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplatePropTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RuleType = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientInfoAccesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ip = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GateType = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Access = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInfoAccesses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientInfoServiceMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EsbApiId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientInfoServiceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInfoServiceMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegisterDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SoapTargetNamespace = table.Column<string>(type: "varchar(200)", nullable: true),
                    ModuleType = table.Column<byte>(type: "tinyint", nullable: false),
                    ModuleSection = table.Column<string>(type: "varchar(200)", nullable: false),
                    AuthenticationSchema = table.Column<byte>(type: "tinyint", nullable: false),
                    ESBConnectionType = table.Column<byte>(type: "tinyint", nullable: false),
                    WsdlPath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceNumbers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceNumbers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegexRolls",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Pattern = table.Column<string>(type: "varchar(5000)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegexRolls", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestCaches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HttpStatusCode = table.Column<int>(type: "int", nullable: true),
                    RequestBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    CacheKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ResponsHeader = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsClientCache = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestCaches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestEndPoints",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    ThumbPrint = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IncludeCertificate = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestEndPoints", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResultMessages",
                columns: table => new
                {
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    FaMessage = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    EnMessage = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultMessages", x => x.RsCode);
                });

            migrationBuilder.CreateTable(
                name: "Scopes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scopes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EncryptionKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransactionIds",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionIds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransactionMappings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SequenceNumber = table.Column<long>(type: "bigint", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    TransactionDate = table.Column<int>(type: "int", nullable: false),
                    InternalRefnumber = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    InternalSequenceCounter = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleTemplatePropOperators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InputType = table.Column<short>(type: "SMALLINT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplatePropOperators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplatePropOperators_BusinessRuleTemplatePropTypes_PropTypeId",
                        column: x => x.PropTypeId,
                        principalTable: "BusinessRuleTemplatePropTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BusinessRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BusinessRuleTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GeneralError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorStatusCode = table.Column<int>(type: "int", nullable: true),
                    SpecialError = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRules_BusinessRuleTemplates_BusinessRuleTemplateId",
                        column: x => x.BusinessRuleTemplateId,
                        principalTable: "BusinessRuleTemplates",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleTemplateProps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrtId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PropTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplateProps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplateProps_BusinessRuleTemplatePropTypes_PropTypeId",
                        column: x => x.PropTypeId,
                        principalTable: "BusinessRuleTemplatePropTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplateProps_BusinessRuleTemplates_BrtId",
                        column: x => x.BrtId,
                        principalTable: "BusinessRuleTemplates",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleTemplatePropTypeMaps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrtId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrtptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplatePropTypeMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplatePropTypeMaps_BusinessRuleTemplatePropTypes_BrtptId",
                        column: x => x.BrtptId,
                        principalTable: "BusinessRuleTemplatePropTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplatePropTypeMaps_BusinessRuleTemplates_BrtId",
                        column: x => x.BrtId,
                        principalTable: "BusinessRuleTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApiKey = table.Column<string>(type: "varchar(50)", nullable: false),
                    PublicKey = table.Column<string>(type: "varchar(8000)", nullable: true),
                    Enabled = table.Column<bool>(type: "bit", nullable: false),
                    RegisterDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CryptographyResponsePublicKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CIFAuthNickname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CIFAuthPassword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BasicAuthUsername = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BasicAuthPassword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BasicAuthGateIndex = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BasicAuthGateType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RedirectAddresses = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ArdInvoiceVerificationTimeout = table.Column<int>(type: "int", nullable: true),
                    SharedSecret = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OrganizationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValidAccounts = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SSOClientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME,'19000101')"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clients_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Headers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OutgoingName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Headers_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModuleApis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    ApiName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApiUrl = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: false),
                    SoapAction = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OperationId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NoLogItems = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    MethodType = table.Column<byte>(type: "tinyint", nullable: false),
                    SoapOutputTag = table.Column<string>(type: "varchar(100)", nullable: true),
                    MediatorNamespace = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IrreversibleMediator = table.Column<string>(type: "varchar(100)", nullable: true),
                    Zone = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    RequestTimeout = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ExecuteMode = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    SkipFailedReverse = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EnableCaching = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CacheValidResponse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CacheExpireTime = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RunningStrategy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    LastIterationMediatorIndex = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MaxCountInGroupServices = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApis_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModuleEndPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "varchar(200)", nullable: false),
                    Certificate = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ContentType = table.Column<string>(type: "varchar(100)", nullable: true),
                    SSLPolicy = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)3),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleEndPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleEndPoints_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mediators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NameSpace = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Zone = table.Column<int>(type: "int", nullable: false),
                    SkipProviderErrors = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Reversible = table.Column<int>(type: "int", nullable: false),
                    RequestEndPoint_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AttachPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestTimeout = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    MediatorType = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME,'19000101')"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mediators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mediators_RequestEndPoints_RequestEndPoint_Id",
                        column: x => x.RequestEndPoint_Id,
                        principalTable: "RequestEndPoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyMsgMappings",
                columns: table => new
                {
                    SourceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceRsCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IPGRsCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ThirdPartyMsgMappings", x => new { x.SourceName, x.SourceRsCode });
                    table.ForeignKey(
                        name: "FK_ThirdPartyMsgMappings_ResultMessages_IPGRsCode",
                        column: x => x.IPGRsCode,
                        principalTable: "ResultMessages",
                        principalColumn: "RsCode");
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleOutputTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Items = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBlackList = table.Column<bool>(type: "bit", nullable: false),
                    BusinessRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleOutputTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleOutputTypes_BusinessRules_BusinessRuleId",
                        column: x => x.BusinessRuleId,
                        principalTable: "BusinessRules",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BusinessRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrtPropId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BrtPropOperatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InputPlace = table.Column<short>(type: "SMALLINT", nullable: false),
                    InputSelectorString = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SpecificError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorStatusCode = table.Column<int>(type: "int", nullable: true),
                    ExpectedValue = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleItems_BusinessRules_BusinessRuleId",
                        column: x => x.BusinessRuleId,
                        principalTable: "BusinessRules",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BusinessRuleItems_BusinessRuleTemplatePropOperators_BrtPropOperatorId",
                        column: x => x.BrtPropOperatorId,
                        principalTable: "BusinessRuleTemplatePropOperators",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BusinessRuleItems_BusinessRuleTemplateProps_BrtPropId",
                        column: x => x.BrtPropId,
                        principalTable: "BusinessRuleTemplateProps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientIps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpAddress = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientIps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientIps_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelatedInvoiceId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    InvoiceState = table.Column<byte>(type: "tinyint", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    DiscountPercentage = table.Column<float>(type: "real", nullable: false),
                    TotalCost = table.Column<int>(type: "int", nullable: false),
                    AgreedCost = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME, '19000101')"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoices_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Subscriptions_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StaticHeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaticHeader", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaticHeader_Headers_Id",
                        column: x => x.Id,
                        principalTable: "Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemHeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    SystemHeaderType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemHeader", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemHeader_Headers_Id",
                        column: x => x.Id,
                        principalTable: "Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransformHeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    IncomingName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeaderType = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransformHeader", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransformHeader_Headers_Id",
                        column: x => x.Id,
                        principalTable: "Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiCacheItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    InputSelectorString = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME,'19000101')"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CONVERT(DATETIME,'19000101')"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiCacheItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiCacheItems_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiInputOutputTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    BankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Cs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dll = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsOutput = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiInputOutputTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiInputOutputTypes_Banks_BankId",
                        column: x => x.BankId,
                        principalTable: "Banks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ModuleApiInputOutputTypes_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiRegexes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleApi_Id = table.Column<int>(type: "int", nullable: false),
                    RegexRoll_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogPort = table.Column<int>(type: "int", nullable: false),
                    RegexInput = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReplacePattern = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiRegexes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiRegexes_ModuleApis_ModuleApi_Id",
                        column: x => x.ModuleApi_Id,
                        principalTable: "ModuleApis",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ModuleApiRegexes_RegexRolls_RegexRoll_Id",
                        column: x => x.RegexRoll_Id,
                        principalTable: "RegexRolls",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ScopeModuleApis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScopeModuleApis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScopeModuleApis_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScopeModuleApis_Scopes_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "Scopes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SoapModuleApiReplaceItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    ItemRoute = table.Column<string>(type: "varchar(400)", nullable: false),
                    ReplaceName = table.Column<string>(type: "varchar(50)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoapModuleApiReplaceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SoapModuleApiReplaceItems_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleTemplateMediators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrtId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MediatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Step = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleTemplateMediators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplateMediators_BusinessRuleTemplates_BrtId",
                        column: x => x.BrtId,
                        principalTable: "BusinessRuleTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusinessRuleTemplateMediators_Mediators_MediatorId",
                        column: x => x.MediatorId,
                        principalTable: "Mediators",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MediatorRegexes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Mediator_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegexRoll_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogPort = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    RegexInput = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReplacePattern = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediatorRegexes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediatorRegexes_Mediators_Mediator_Id",
                        column: x => x.Mediator_Id,
                        principalTable: "Mediators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MediatorRegexes_RegexRolls_RegexRoll_Id",
                        column: x => x.RegexRoll_Id,
                        principalTable: "RegexRolls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiSteps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NameSpace = table.Column<string>(type: "varchar(500)", nullable: false),
                    Zone = table.Column<int>(type: "int", nullable: false),
                    SkipProviderErrors = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Reversible = table.Column<int>(type: "int", nullable: false),
                    RequestEndPoint_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AttachPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Step = table.Column<int>(type: "int", nullable: false),
                    ModuleApi_Id = table.Column<int>(type: "int", nullable: true),
                    Mediator_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UseSimulator = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RequestTimeout = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiSteps_Mediators_Mediator_Id",
                        column: x => x.Mediator_Id,
                        principalTable: "Mediators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModuleApiSteps_ModuleApis_ModuleApi_Id",
                        column: x => x.ModuleApi_Id,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModuleApiSteps_RequestEndPoints_RequestEndPoint_Id",
                        column: x => x.RequestEndPoint_Id,
                        principalTable: "RequestEndPoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionApis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubscriptionId = table.Column<int>(type: "int", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsResponseSignMandatory = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsRequestEncryptionMandatory = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsResponseEncryptionMandatory = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Port = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionApis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionApis_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SubscriptionApis_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionEndpoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Weight = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SubscriptionId = table.Column<int>(type: "int", nullable: false),
                    ModuleEndPointId = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionEndpoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionEndpoints_ModuleEndPoints_ModuleEndPointId",
                        column: x => x.ModuleEndPointId,
                        principalTable: "ModuleEndPoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubscriptionEndpoints_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionIpLimitations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubscriptionId = table.Column<int>(type: "int", nullable: false),
                    FromIpAddress = table.Column<string>(type: "varchar(50)", nullable: false),
                    ToIpAddress = table.Column<string>(type: "varchar(50)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionIpLimitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionIpLimitations_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BusinessRuleMaps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GeneralError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorStatusCode = table.Column<int>(type: "int", nullable: true),
                    SpecialError = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsOriginal = table.Column<bool>(type: "bit", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    SubscriptionApiId = table.Column<int>(type: "int", nullable: true),
                    BusinessRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRuleMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessRuleMaps_BusinessRules_BusinessRuleId",
                        column: x => x.BusinessRuleId,
                        principalTable: "BusinessRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusinessRuleMaps_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusinessRuleMaps_SubscriptionApis_SubscriptionApiId",
                        column: x => x.SubscriptionApiId,
                        principalTable: "SubscriptionApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    SubscriptionApiId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    RequestCount = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_SubscriptionApis_SubscriptionApiId",
                        column: x => x.SubscriptionApiId,
                        principalTable: "SubscriptionApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RequestLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    SubscriptionApiId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    ResponseDateTime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    RequestUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    RequestBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModuleId = table.Column<int>(type: "int", nullable: true),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    EsbRequestZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RequestIp = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    TotalResponseTime = table.Column<double>(type: "float", nullable: true),
                    EsbResponseTimes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProxyResponseTimes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsSuccessStatusCode = table.Column<bool>(type: "bit", nullable: true),
                    HttpStatusCode = table.Column<int>(type: "int", nullable: true),
                    FromCache = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestLogs_SubscriptionApis_SubscriptionApiId",
                        column: x => x.SubscriptionApiId,
                        principalTable: "SubscriptionApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionApiPrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubscriptionApiId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionApiPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionApiPrices_SubscriptionApis_SubscriptionApiId",
                        column: x => x.SubscriptionApiId,
                        principalTable: "SubscriptionApis",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionApiRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubscriptionApiId = table.Column<int>(type: "int", nullable: false),
                    CallsCount = table.Column<int>(type: "int", nullable: true),
                    PeriodType = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionApiRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionApiRules_SubscriptionApis_SubscriptionApiId",
                        column: x => x.SubscriptionApiId,
                        principalTable: "SubscriptionApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleItems_BrtPropId",
                table: "BusinessRuleItems",
                column: "BrtPropId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleItems_BrtPropOperatorId",
                table: "BusinessRuleItems",
                column: "BrtPropOperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleItems_BusinessRuleId",
                table: "BusinessRuleItems",
                column: "BusinessRuleId");

            migrationBuilder.CreateIndex(
                name: "PK_dbo.BusinessRuleItems",
                table: "BusinessRuleItems",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleMaps_BusinessRuleId",
                table: "BusinessRuleMaps",
                column: "BusinessRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleMaps_ModuleApiId",
                table: "BusinessRuleMaps",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleMaps_SubscriptionApiId",
                table: "BusinessRuleMaps",
                column: "SubscriptionApiId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleModuleApiSubApiMap_IsActive",
                table: "BusinessRuleMaps",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleModuleApiSubApiMap_IsOriginal",
                table: "BusinessRuleMaps",
                column: "IsOriginal");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleOutputType_IsBlackList",
                table: "BusinessRuleOutputTypes",
                column: "IsBlackList");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleOutputTypes_BusinessRuleId",
                table: "BusinessRuleOutputTypes",
                column: "BusinessRuleId");

            migrationBuilder.CreateIndex(
                name: "PK_dbo.BusinessRuleOutputTypes",
                table: "BusinessRuleOutputTypes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRule_IsActive",
                table: "BusinessRules",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRules_BusinessRuleTemplateId",
                table: "BusinessRules",
                column: "BusinessRuleTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplateMediators_BrtId",
                table: "BusinessRuleTemplateMediators",
                column: "BrtId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplateMediators_MediatorId",
                table: "BusinessRuleTemplateMediators",
                column: "MediatorId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplatePropOperators_PropTypeId",
                table: "BusinessRuleTemplatePropOperators",
                column: "PropTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplateProps_BrtId",
                table: "BusinessRuleTemplateProps",
                column: "BrtId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplateProps_PropTypeId",
                table: "BusinessRuleTemplateProps",
                column: "PropTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplatePropTypeMaps_BrtId",
                table: "BusinessRuleTemplatePropTypeMaps",
                column: "BrtId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRuleTemplatePropTypeMaps_BrtptId",
                table: "BusinessRuleTemplatePropTypeMaps",
                column: "BrtptId");

            migrationBuilder.CreateIndex(
                name: "PK_dbo.BusinessRuleTemplatePropTypeMaps",
                table: "BusinessRuleTemplatePropTypeMaps",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ClientIp_IpAddress",
                table: "ClientIps",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_ClientIps_ClientId",
                table: "ClientIps",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ApiKey",
                table: "Clients",
                column: "ApiKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_CustomerId",
                table: "Clients",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleId",
                table: "Headers",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_InvoiceId",
                table: "InvoiceItems",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_SubscriptionApiId",
                table: "InvoiceItems",
                column: "SubscriptionApiId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ClientId",
                table: "Invoices",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_MediatorRegexes_Mediator_Id",
                table: "MediatorRegexes",
                column: "Mediator_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MediatorRegexes_RegexRoll_Id",
                table: "MediatorRegexes",
                column: "RegexRoll_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Mediators_RequestEndPoint_Id",
                table: "Mediators",
                column: "RequestEndPoint_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiCacheItems_ModuleApiId",
                table: "ModuleApiCacheItems",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiInputOutputType_IsActive",
                table: "ModuleApiInputOutputTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiInputOutputType_IsOutput",
                table: "ModuleApiInputOutputTypes",
                column: "IsOutput");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiInputOutputTypes_BankId",
                table: "ModuleApiInputOutputTypes",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiInputOutputTypes_ModuleApiId",
                table: "ModuleApiInputOutputTypes",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiRegexes_ModuleApi_Id",
                table: "ModuleApiRegexes",
                column: "ModuleApi_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiRegexes_RegexRoll_Id",
                table: "ModuleApiRegexes",
                column: "RegexRoll_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleId&ApiUrl&MethodType&SoapAction",
                table: "ModuleApis",
                columns: new[] { "ModuleId", "ApiUrl", "MethodType", "SoapAction" },
                unique: true,
                filter: "[ApiUrl] IS NOT NULL AND [SoapAction] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleId&OperationId&SoapAction",
                table: "ModuleApis",
                columns: new[] { "ModuleId", "OperationId", "SoapAction" },
                unique: true,
                filter: "[OperationId] IS NOT NULL AND [SoapAction] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiSteps_Mediator_Id",
                table: "ModuleApiSteps",
                column: "Mediator_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiSteps_ModuleApi_Id",
                table: "ModuleApiSteps",
                column: "ModuleApi_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiSteps_RequestEndPoint_Id",
                table: "ModuleApiSteps",
                column: "RequestEndPoint_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleEndPoints_ModuleId",
                table: "ModuleEndPoints",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_Modules_ModuleSection",
                table: "Modules",
                column: "ModuleSection",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestCache_CacheKey",
                table: "RequestCaches",
                column: "CacheKey");

            migrationBuilder.CreateIndex(
                name: "IX_RequestCache_ExpireDateTime",
                table: "RequestCaches",
                column: "ExpireDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ClientId",
                table: "RequestLogs",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_FromCache",
                table: "RequestLogs",
                column: "FromCache");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_HttpStatusCode",
                table: "RequestLogs",
                column: "HttpStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_Id",
                table: "RequestLogs",
                column: "Id",
                unique: true)
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_IsSuccessStatusCode",
                table: "RequestLogs",
                column: "IsSuccessStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ModuleApiId",
                table: "RequestLogs",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ModuleId",
                table: "RequestLogs",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_RequestDateTime",
                table: "RequestLogs",
                column: "RequestDateTime")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_RequestId",
                table: "RequestLogs",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ResponseDateTime",
                table: "RequestLogs",
                column: "ResponseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_SubscriptionApiId",
                table: "RequestLogs",
                column: "SubscriptionApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultMessages_Title",
                table: "ResultMessages",
                column: "Title",
                unique: true)
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_ScopeModuleApis_ModuleApiId",
                table: "ScopeModuleApis",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeModuleApis_ScopeId",
                table: "ScopeModuleApis",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRoute&ModuleApiId",
                table: "SoapModuleApiReplaceItems",
                columns: new[] { "ItemRoute", "ModuleApiId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SoapModuleApiReplaceItems_ModuleApiId",
                table: "SoapModuleApiReplaceItems",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionApiId&FromDate",
                table: "SubscriptionApiPrices",
                columns: new[] { "SubscriptionApiId", "FromDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionApiActionId&PeriodType",
                table: "SubscriptionApiRules",
                columns: new[] { "SubscriptionApiId", "PeriodType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionApis_ModuleApiId",
                table: "SubscriptionApis",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionId&ApiActionId",
                table: "SubscriptionApis",
                columns: new[] { "SubscriptionId", "ModuleApiId" },
                unique: true)
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionEndpoints_ModuleEndPointId",
                table: "SubscriptionEndpoints",
                column: "ModuleEndPointId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionId&ApiEndpointId",
                table: "SubscriptionEndpoints",
                columns: new[] { "SubscriptionId", "ModuleEndPointId" },
                unique: true)
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionIpLimitations_SubscriptionId",
                table: "SubscriptionIpLimitations",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientId&ApiId",
                table: "Subscriptions",
                columns: new[] { "ClientId", "ModuleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_ModuleId",
                table: "Subscriptions",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMsgMappings_IPGRsCode",
                table: "ThirdPartyMsgMappings",
                column: "IPGRsCode");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceNumber&TransactionDate&ClientId",
                table: "TransactionMappings",
                columns: new[] { "SequenceNumber", "TransactionDate", "ClientId", "InternalRefnumber", "InternalSequenceCounter" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArdPaymentInvoice");

            migrationBuilder.DropTable(
                name: "BusinessRuleItems");

            migrationBuilder.DropTable(
                name: "BusinessRuleMaps");

            migrationBuilder.DropTable(
                name: "BusinessRuleOutputTypes");

            migrationBuilder.DropTable(
                name: "BusinessRuleTemplateMediators");

            migrationBuilder.DropTable(
                name: "BusinessRuleTemplatePropTypeMaps");

            migrationBuilder.DropTable(
                name: "ClientInfoAccesses");

            migrationBuilder.DropTable(
                name: "ClientInfoServiceMappings");

            migrationBuilder.DropTable(
                name: "ClientIps");

            migrationBuilder.DropTable(
                name: "InvoiceItems");

            migrationBuilder.DropTable(
                name: "MediatorRegexes");

            migrationBuilder.DropTable(
                name: "ModuleApiCacheItems");

            migrationBuilder.DropTable(
                name: "ModuleApiInputOutputTypes");

            migrationBuilder.DropTable(
                name: "ModuleApiRegexes");

            migrationBuilder.DropTable(
                name: "ModuleApiSteps");

            migrationBuilder.DropTable(
                name: "ReferenceNumbers");

            migrationBuilder.DropTable(
                name: "RequestCaches");

            migrationBuilder.DropTable(
                name: "RequestLogs");

            migrationBuilder.DropTable(
                name: "ScopeModuleApis");

            migrationBuilder.DropTable(
                name: "SoapModuleApiReplaceItems");

            migrationBuilder.DropTable(
                name: "StaticHeader");

            migrationBuilder.DropTable(
                name: "SubscriptionApiPrices");

            migrationBuilder.DropTable(
                name: "SubscriptionApiRules");

            migrationBuilder.DropTable(
                name: "SubscriptionEndpoints");

            migrationBuilder.DropTable(
                name: "SubscriptionIpLimitations");

            migrationBuilder.DropTable(
                name: "SystemHeader");

            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DropTable(
                name: "ThirdPartyMsgMappings");

            migrationBuilder.DropTable(
                name: "TransactionIds");

            migrationBuilder.DropTable(
                name: "TransactionMappings");

            migrationBuilder.DropTable(
                name: "TransformHeader");

            migrationBuilder.DropTable(
                name: "BusinessRuleTemplatePropOperators");

            migrationBuilder.DropTable(
                name: "BusinessRuleTemplateProps");

            migrationBuilder.DropTable(
                name: "BusinessRules");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Banks");

            migrationBuilder.DropTable(
                name: "RegexRolls");

            migrationBuilder.DropTable(
                name: "Mediators");

            migrationBuilder.DropTable(
                name: "Scopes");

            migrationBuilder.DropTable(
                name: "SubscriptionApis");

            migrationBuilder.DropTable(
                name: "ModuleEndPoints");

            migrationBuilder.DropTable(
                name: "ResultMessages");

            migrationBuilder.DropTable(
                name: "Headers");

            migrationBuilder.DropTable(
                name: "BusinessRuleTemplatePropTypes");

            migrationBuilder.DropTable(
                name: "BusinessRuleTemplates");

            migrationBuilder.DropTable(
                name: "RequestEndPoints");

            migrationBuilder.DropTable(
                name: "ModuleApis");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
