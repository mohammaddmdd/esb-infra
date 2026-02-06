using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AssuranceEditTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "Index_TransactionCode ",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                newName: "Index_TransactionCode");

            migrationBuilder.CreateTable(
                name: "AssuranceEditTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    DifferenceInsuranceAmount = table.Column<long>(nullable: false),
                    InsuranceDate = table.Column<string>(nullable: true),
                    InsuranceDeadLine = table.Column<string>(nullable: true),
                    InsuranceNumber = table.Column<string>(nullable: true),
                    InsuranceCompany = table.Column<string>(nullable: true),
                    Serial = table.Column<string>(nullable: true),
                    CustomerAccount = table.Column<string>(nullable: true),
                    CustomerComment = table.Column<string>(nullable: true),
                    InsurerShare = table.Column<long>(nullable: false),
                    InsurerAccount = table.Column<string>(nullable: true),
                    InsurerComment = table.Column<string>(nullable: true),
                    BankShare = table.Column<string>(nullable: true),
                    BankAccount = table.Column<string>(nullable: true),
                    BankComment = table.Column<string>(nullable: true),
                    TransactionCode = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    TransactionType = table.Column<int>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    RsCode = table.Column<int>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    ErrorCode = table.Column<string>(nullable: true),
                    CreateDateTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssuranceEditTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssuranceEditTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "Index_Serial",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "Serial");

            migrationBuilder.CreateIndex(
                name: "IX_AssuranceEditTransactions_TransactionId",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "Index_TransactionType",
                schema: "Transaction",
                table: "AssuranceEditTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssuranceEditTransactions",
                schema: "Transaction");

            migrationBuilder.RenameIndex(
                name: "Index_TransactionCode",
                schema: "Transaction",
                table: "ChequeWithrawTransactions",
                newName: "Index_TransactionCode ");
        }
    }
}
