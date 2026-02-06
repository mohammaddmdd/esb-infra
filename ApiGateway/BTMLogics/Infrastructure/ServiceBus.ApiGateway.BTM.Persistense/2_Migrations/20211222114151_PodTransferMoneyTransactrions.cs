using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class PodTransferMoneyTransactrions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PodTransferMoneyTransactrions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SrcUserId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Wallet = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ToolCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ToolId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Count = table.Column<int>(type: "int", nullable: true),
                    Ott = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ErrorCode = table.Column<long>(type: "bigint", nullable: true),
                    TransferTransactionId = table.Column<long>(type: "bigint", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UniqueId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CurrencyCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    WalletCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UserSsoId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UserSsoIssuerCode = table.Column<long>(type: "bigint", nullable: true),
                    ProfileFirstName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ProfileLastName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ProfileNickName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ProfileJoinDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProfileUserId = table.Column<long>(type: "bigint", nullable: true),
                    ProfileUserName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ProfileSsoId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PodDescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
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
                    table.PrimaryKey("PK_PodTransferMoneyTransactrions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PodTransferMoneyTransactrions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_Amount",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "Amount");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_BaseDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_CreateDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_Id",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "Id",
                unique: true)
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_IsSuccess",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_ReferenceNumber",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_RequestId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_SrcUserId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "SrcUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_TransactionType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_UniqueId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "UniqueId");

            migrationBuilder.CreateIndex(
                name: "IX_PPodTransferMoneyTransactrion_InsertDate",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "InsertDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PodTransferMoneyTransactrions",
                schema: "Transaction");
        }
    }
}
