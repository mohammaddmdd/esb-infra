using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class Terminals : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Terminals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<long>(type: "bigint", nullable: false),
                    MerchId = table.Column<long>(type: "bigint", nullable: false),
                    PublicKey = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Exponent = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    DepositNumber = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AllowedMultiPayment = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TwoStep = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Timeout = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    AllowedBillPayment = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TerminalType = table.Column<long>(type: "bigint", nullable: false, defaultValue: 59L),
                    WebSiteUrl = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    SmallLogo = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    LargeLogo = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ChannelType = table.Column<int>(type: "int", nullable: true),
                    AllowedShaparakPayment = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CheckDomain = table.Column<bool>(type: "bit", nullable: false),
                    MultiPaymentTransferType = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    ValidAccountList = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    BankCommission = table.Column<decimal>(type: "decimal(18,2)", nullable: true, defaultValueSql: "0"),
                    AllowedSettlementDays = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    AllowedOcp = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ReceiptCountDownTime = table.Column<int>(type: "int", nullable: true, defaultValue: 20),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    HasInstantConfirmation = table.Column<bool>(type: "bit", nullable: true),
                    AllowedToPostMerchantName = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    EnableTransactionInCutOff = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Terminals", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_MerchId",
                table: "Terminals",
                column: "MerchId");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_TermId",
                table: "Terminals",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_TermIdMerchId",
                table: "Terminals",
                columns: new[] { "TermId", "MerchId" });

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_TermIdMerchIdEnabled",
                table: "Terminals",
                columns: new[] { "TermId", "MerchId", "Enabled" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Terminals");
        }
    }
}
