using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddGetFollowCdTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GetFollowCdTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ErrorCode = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NationalCd = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LegalId = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ShahabCd = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BankCode = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AccountType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ShebaId = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AccountNature = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AccountState = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    OpenDate = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DepositType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FollowCodeRequest = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FollowCodeResponse = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GetFollowCdTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GetFollowCdTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_BaseDateTime",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_CreateDateTime",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_InsertDate",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_IsSuccess",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_RequestId",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_RsCode",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_TransactionId",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_GetFollowCdTransaction_TransactionType",
                schema: "Transaction",
                table: "GetFollowCdTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GetFollowCdTransactions",
                schema: "Transaction");
        }
    }
}
