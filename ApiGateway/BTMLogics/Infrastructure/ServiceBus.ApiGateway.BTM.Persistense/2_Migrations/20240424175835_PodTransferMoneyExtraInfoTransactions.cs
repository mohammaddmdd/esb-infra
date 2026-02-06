using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class PodTransferMoneyExtraInfoTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Count",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "CurrencyCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ExtraInfo",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "Ott",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ProfileFirstName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ProfileJoinDate",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ProfileLastName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ProfileNickName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ProfileSsoId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ProfileUserName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "UserName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "UserSsoId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "UserSsoIssuerCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "Wallet",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "WalletCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.CreateTable(
                name: "PodTransferMoneyExtraInfoTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SourceIban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DestinationIban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiverFullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DocumentItemRelateBranchCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DocumentItemRelateBranchName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SenderFullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DetailTypeId = table.Column<int>(type: "int", nullable: true),
                    DetailType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SenderFirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SenderLastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PaymentBillNumber = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    IsCash = table.Column<int>(type: "int", nullable: true),
                    RequestNationalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PodTransferMoneyTransactionId = table.Column<int>(type: "int", nullable: false),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PodTransferMoneyExtraInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PodTransferMoneyExtraInfoTransactions_PodTransferMoneyTransactrions_PodTransferMoneyTransactionId",
                        column: x => x.PodTransferMoneyTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "PodTransferMoneyTransactrions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_BaseDateTime",
                schema: "Transaction",
                table: "PodTransferMoneyExtraInfoTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_DetailType",
                schema: "Transaction",
                table: "PodTransferMoneyExtraInfoTransactions",
                column: "DetailType");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_InsertDate",
                schema: "Transaction",
                table: "PodTransferMoneyExtraInfoTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_PodTransferMoneyTransactionId",
                schema: "Transaction",
                table: "PodTransferMoneyExtraInfoTransactions",
                column: "PodTransferMoneyTransactionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyExtraInfo_SourceIban",
                schema: "Transaction",
                table: "PodTransferMoneyExtraInfoTransactions",
                column: "SourceIban");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PodTransferMoneyExtraInfoTransactions",
                schema: "Transaction");

            migrationBuilder.AddColumn<int>(
                name: "Count",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtraInfo",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ott",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileFirstName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProfileJoinDate",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileLastName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileNickName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileSsoId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileUserName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserSsoId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserSsoIssuerCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Wallet",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WalletCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }
    }
}
