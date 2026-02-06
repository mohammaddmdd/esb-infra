using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class InitialTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Transaction");

            migrationBuilder.CreateTable(
                name: "Notifications",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 450, nullable: false),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    NotifKind = table.Column<int>(nullable: false),
                    Body = table.Column<string>(nullable: true),
                    RetryCount = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificationStories",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<string>(maxLength: 450, nullable: false),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    NotifKind = table.Column<int>(nullable: false),
                    RequestBody = table.Column<string>(nullable: true),
                    ResponseBody = table.Column<string>(nullable: true),
                    RetryCount = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationStories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                schema: "Transaction",
                columns: table => new
                {
                    TransactionId = table.Column<string>(nullable: false),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    TransactionDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.TransactionId);
                });

            migrationBuilder.CreateTable(
                name: "ArdTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    SourceAccountNumber = table.Column<string>(nullable: true),
                    DocNumber = table.Column<string>(nullable: true),
                    TotalAmount = table.Column<long>(nullable: false),
                    PaymentId = table.Column<string>(nullable: true),
                    SecondPaymentId = table.Column<string>(nullable: true),
                    DestinationTransferInfoList = table.Column<string>(nullable: true),
                    EscrowAccountNumber = table.Column<string>(nullable: true),
                    SecondDocNumber = table.Column<string>(nullable: true),
                    ErrorCode = table.Column<string>(nullable: true),
                    RsCode = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionCode = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    BillSerialNumber = table.Column<string>(nullable: true),
                    SecondaryBillSerialNumber = table.Column<string>(nullable: true),
                    TransactionId = table.Column<string>(nullable: true),
                    State = table.Column<int>(nullable: false),
                    TransactionType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArdTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArdTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssuranceTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    InsuranceAmount = table.Column<long>(nullable: false),
                    InsuranceDate = table.Column<string>(nullable: true),
                    InsuranceDeadLine = table.Column<string>(nullable: true),
                    InsuranceNumber = table.Column<string>(nullable: true),
                    RequestedInsurance = table.Column<string>(nullable: true),
                    InsuranceCompany = table.Column<string>(nullable: true),
                    Serial = table.Column<string>(nullable: true),
                    TransactionCode = table.Column<string>(nullable: true),
                    CustomerAccount = table.Column<string>(nullable: true),
                    CustomerComment = table.Column<string>(nullable: true),
                    InsurerShare = table.Column<string>(nullable: true),
                    InsurerComment = table.Column<string>(nullable: true),
                    BankShare = table.Column<string>(nullable: true),
                    BankComment = table.Column<string>(nullable: true),
                    InsurerAccount = table.Column<string>(nullable: true),
                    BankAccount = table.Column<string>(nullable: true),
                    RsCode = table.Column<int>(nullable: false),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssuranceTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssuranceTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BillChargeTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<int>(nullable: false),
                    Guid = table.Column<string>(nullable: true),
                    BranchIndex = table.Column<string>(nullable: true),
                    RegionIndex = table.Column<string>(nullable: true),
                    RequestDate = table.Column<string>(nullable: true),
                    RequestTime = table.Column<string>(nullable: true),
                    RsCode = table.Column<int>(nullable: false),
                    Error = table.Column<string>(nullable: true),
                    Amount = table.Column<string>(nullable: true),
                    BillId = table.Column<string>(nullable: true),
                    PaymentId = table.Column<string>(nullable: true),
                    Period = table.Column<string>(nullable: true),
                    OrganizationType = table.Column<string>(nullable: true),
                    FileNumber = table.Column<string>(nullable: true),
                    CompanyCode = table.Column<string>(nullable: true),
                    PAN = table.Column<string>(nullable: true),
                    ReferenceNo = table.Column<string>(nullable: true),
                    TraceNo = table.Column<string>(nullable: true),
                    TerminalType = table.Column<string>(nullable: true),
                    ReceivedDt = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    jwtToken = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillChargeTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillChargeTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChargingTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    SerialNum = table.Column<string>(nullable: true),
                    Pin = table.Column<string>(nullable: true),
                    TraceNo = table.Column<string>(nullable: true),
                    ReferenceNo = table.Column<string>(nullable: true),
                    ReceivedDt = table.Column<string>(nullable: true),
                    Guid = table.Column<string>(nullable: true),
                    RsCode = table.Column<string>(nullable: true),
                    Error = table.Column<string>(nullable: true),
                    ProductId = table.Column<int>(nullable: false),
                    ProductItems = table.Column<string>(nullable: true),
                    CompanyCode = table.Column<string>(nullable: true),
                    ChargeCount = table.Column<int>(nullable: false),
                    ChargeAmt = table.Column<long>(nullable: false),
                    PAN = table.Column<string>(nullable: true),
                    BranchIndex = table.Column<string>(nullable: true),
                    RegionIndex = table.Column<string>(nullable: true),
                    RequestDate = table.Column<string>(nullable: true),
                    RequestTime = table.Column<string>(nullable: true),
                    TerminalType = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    jwtToken = table.Column<string>(nullable: true),
                    TransactionId = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargingTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargingTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IssueTransaction",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    SourceAccountNumber = table.Column<string>(nullable: true),
                    DocNumber = table.Column<string>(nullable: true),
                    TotalAmount = table.Column<long>(nullable: false),
                    PaymentId = table.Column<string>(nullable: true),
                    SecondPaymentId = table.Column<string>(nullable: true),
                    DestinationTransferInfoList = table.Column<string>(nullable: true),
                    SecondDocNumber = table.Column<string>(nullable: true),
                    ErrorCode = table.Column<string>(nullable: true),
                    RsCode = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionCode = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    BillSerialNumber = table.Column<string>(nullable: true),
                    SecondaryBillSerialNumber = table.Column<string>(nullable: true),
                    TransactionId = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IssueTransaction_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PayaTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransferMoneyBillNumber = table.Column<string>(nullable: true),
                    EndToEndId = table.Column<string>(nullable: true),
                    CustomerNumber = table.Column<string>(nullable: true),
                    DestinationIBAN = table.Column<string>(nullable: true),
                    NationalCode = table.Column<string>(nullable: true),
                    Amount = table.Column<string>(nullable: true),
                    SourceDepositNumber = table.Column<string>(nullable: true),
                    DepositIBAN = table.Column<string>(nullable: true),
                    TransactionCode = table.Column<string>(nullable: true),
                    SpecialNumber = table.Column<string>(nullable: true),
                    FullName = table.Column<string>(nullable: true),
                    AccountType = table.Column<string>(nullable: true),
                    DestAccount = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayaTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PayaTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReverseJobInfos",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    RetryCount = table.Column<int>(nullable: false),
                    TransactionId = table.Column<string>(maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReverseJobInfos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReverseJobInfos_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SatnaTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    CustomerNumber = table.Column<string>(nullable: true),
                    DestinationIBAN = table.Column<string>(nullable: true),
                    NationalCode = table.Column<string>(nullable: true),
                    Amount = table.Column<string>(nullable: true),
                    SourceDepositNumber = table.Column<string>(nullable: true),
                    DepositIBAN = table.Column<string>(nullable: true),
                    TransactionCode = table.Column<string>(nullable: true),
                    SpecialNumber = table.Column<string>(nullable: true),
                    FullName = table.Column<string>(nullable: true),
                    AccountType = table.Column<string>(nullable: true),
                    DestAccount = table.Column<string>(nullable: true),
                    Date = table.Column<string>(nullable: true),
                    RsCode = table.Column<string>(nullable: true),
                    UserReferenceNumber = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SatnaTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SatnaTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "Index_InsertDate",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceTransactions_TransactionId",
                schema: "Transaction",
                table: "AssuranceTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_BillChargeTransactions_TransactionId",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "BillChargeTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransactions_TransactionId",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "ChargingTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "Index_InsertDate",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransaction_TransactionId",
                schema: "Transaction",
                table: "IssueTransaction",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_NotifKind",
                schema: "Transaction",
                table: "Notifications",
                column: "NotifKind");

            migrationBuilder.CreateIndex(
                name: "Index_NotifKind",
                schema: "Transaction",
                table: "NotificationStories",
                column: "NotifKind");

            migrationBuilder.CreateIndex(
                name: "IX_PayaTransactions_TransactionId",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "PayaTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "Index_InsertDate",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionId",
                schema: "Transaction",
                table: "ReverseJobInfos",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaTransactions_TransactionId",
                schema: "Transaction",
                table: "SatnaTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "SatnaTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionDate",
                schema: "Transaction",
                table: "Transactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionId",
                schema: "Transaction",
                table: "Transactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArdTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "AssuranceTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "BillChargeTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "ChargingTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "IssueTransaction",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "Notifications",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "NotificationStories",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "PayaTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "ReverseJobInfos",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "SatnaTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "Transactions",
                schema: "Transaction");
        }
    }
}
