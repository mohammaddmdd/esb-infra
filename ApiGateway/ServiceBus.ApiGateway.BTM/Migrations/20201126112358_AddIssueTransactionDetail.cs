using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddIssueTransactionDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IssueTransactionDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    IsDeptor = table.Column<bool>(nullable: false),
                    AccountNumber = table.Column<string>(maxLength: 50, nullable: true),
                    BranchCode = table.Column<string>(maxLength: 50, nullable: true),
                    Amount = table.Column<long>(nullable: false),
                    Comment = table.Column<string>(maxLength: 4000, nullable: true),
                    DocumentItemType = table.Column<string>(maxLength: 50, nullable: true),
                    IssueTransactionId = table.Column<int>(nullable: false),
                    BaseDateTime = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueTransactionDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IssueTransactionDetails_IssueTransaction_IssueTransactionId",
                        column: x => x.IssueTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "IssueTransaction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_AccountNumber",
                schema: "Transaction",
                table: "IssueTransactionDetails",
                column: "AccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_BaseDateTime",
                schema: "Transaction",
                table: "IssueTransactionDetails",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_BranchCode",
                schema: "Transaction",
                table: "IssueTransactionDetails",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_DocumentItemType",
                schema: "Transaction",
                table: "IssueTransactionDetails",
                column: "DocumentItemType");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_InsertDate",
                schema: "Transaction",
                table: "IssueTransactionDetails",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_IssueTransactionDetail_IssueTransactionId",
                schema: "Transaction",
                table: "IssueTransactionDetails",
                column: "IssueTransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IssueTransactionDetails",
                schema: "Transaction");
        }
    }
}
