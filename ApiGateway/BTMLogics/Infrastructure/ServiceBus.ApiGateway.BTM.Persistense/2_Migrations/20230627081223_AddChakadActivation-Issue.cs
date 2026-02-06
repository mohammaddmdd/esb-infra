using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddChakadActivationIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChakadActivationTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ShahabId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdType = table.Column<int>(type: "int", nullable: false),
                    ChallengeCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActivationTicketId = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChakadActivationTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChakadActivationTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChakadChequeIssueTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SayadId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SerialNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SeriesNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FromIban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Amount = table.Column<long>(type: "bigint", nullable: true),
                    DueDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ToIban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChequeType = table.Column<int>(type: "int", nullable: true),
                    ChequeMedia = table.Column<int>(type: "int", nullable: true),
                    Currency = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChakadChequeIssueTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChakadChequeIssueTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChakadCustomerDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ShahabId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdType = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalStamp = table.Column<int>(type: "int", nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ServiceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ActivationId = table.Column<int>(type: "int", nullable: true),
                    ChequeIssueId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChakadCustomerDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChakadCustomerDetails_ChakadActivationTransactions_ActivationId",
                        column: x => x.ActivationId,
                        principalSchema: "Transaction",
                        principalTable: "ChakadActivationTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChakadCustomerDetails_ChakadChequeIssueTransactions_ChequeIssueId",
                        column: x => x.ChequeIssueId,
                        principalSchema: "Transaction",
                        principalTable: "ChakadChequeIssueTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_BaseDateTime",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_CreateDateTime",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_IdCode",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "IdCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_IdType",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "IdType");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_InsertDate",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_IsSuccess",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_MobileNumber",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "MobileNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_RequestId",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_RsCode",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_ShahabId",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "ShahabId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_TransactionId",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadActivation_TransactionType",
                schema: "Transaction",
                table: "ChakadActivationTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_BaseDateTime",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_CreateDateTime",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_FromIban",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "FromIban");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_InsertDate",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_IsSuccess",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_RequestId",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_RsCode",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_SayadId",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "SayadId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_ToIban",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "ToIban");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_TransactionId",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadChequeIssue_TransactionType",
                schema: "Transaction",
                table: "ChakadChequeIssueTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_BaseDateTime",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_CustomerType",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "CustomerType");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_IdCode",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "IdCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_IdType",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "IdType");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_ServiceName",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "ServiceName");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetail_ShahabId",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "ShahabId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetails_ActivationId",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "ActivationId");

            migrationBuilder.CreateIndex(
                name: "IX_ChakadCustomerDetails_ChequeIssueId",
                schema: "Transaction",
                table: "ChakadCustomerDetails",
                column: "ChequeIssueId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChakadCustomerDetails",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "ChakadActivationTransactions",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "ChakadChequeIssueTransactions",
                schema: "Transaction");
        }
    }
}
