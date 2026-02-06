using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddIssueSecondaryCardTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IssueSecondaryCardTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionType = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    RsCode = table.Column<int>(nullable: false),
                    Message = table.Column<string>(maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    FlowIndex = table.Column<int>(nullable: false),
                    PersianName = table.Column<string>(maxLength: 300, nullable: true),
                    EnglishName = table.Column<string>(maxLength: 300, nullable: true),
                    IssueDate = table.Column<string>(maxLength: 50, nullable: true),
                    ExpireDate = table.Column<string>(maxLength: 50, nullable: true),
                    CustomerNumber = table.Column<string>(maxLength: 50, nullable: true),
                    NationalId = table.Column<string>(maxLength: 20, nullable: true),
                    CardNumber = table.Column<string>(maxLength: 20, nullable: true),
                    BranchCode = table.Column<string>(maxLength: 20, nullable: true),
                    BranchName = table.Column<string>(maxLength: 100, nullable: true),
                    CardGroupName = table.Column<string>(maxLength: 100, nullable: true),
                    DocNumbers = table.Column<string>(maxLength: 450, nullable: true),
                    DepositNumber = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueSecondaryCardTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IssueSecondaryCardTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IssueSecondaryCardTransactions_TransactionId",
                schema: "Transaction",
                table: "IssueSecondaryCardTransactions",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IssueSecondaryCardTransactions",
                schema: "Transaction");
        }
    }
}
