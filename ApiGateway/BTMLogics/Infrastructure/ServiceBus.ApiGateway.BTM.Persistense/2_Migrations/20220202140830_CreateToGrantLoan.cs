using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class CreateToGrantLoan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetaData",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CreateToGrantLoanTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerNumber = table.Column<int>(type: "int", nullable: false),
                    LoanTypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    GrantAmount = table.Column<long>(type: "bigint", nullable: false),
                    ManualId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GrantDepositNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MetaData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: false),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreateToGrantLoanTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreateToGrantLoanTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_BaseDateTime",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_InsertDate",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_IsSuccess",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_RequestId",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_TransactionId",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateToGrantLoanTransactions_TransactionType",
                schema: "Transaction",
                table: "CreateToGrantLoanTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreateToGrantLoanTransactions",
                schema: "Transaction");

            migrationBuilder.DropColumn(
                name: "MetaData",
                schema: "Transaction",
                table: "InstallmentPaymentTransactions");
        }
    }
}
