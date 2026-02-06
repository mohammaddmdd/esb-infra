using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class addDirectChargeTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DirectChargingTransactions",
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
                    RequestId = table.Column<string>(maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(nullable: true),
                    FlowIndex = table.Column<int>(nullable: false),
                    Guid = table.Column<string>(maxLength: 50, nullable: true),
                    ProductId = table.Column<string>(maxLength: 10, nullable: true),
                    ChargeType = table.Column<int>(nullable: false),
                    TopUpType = table.Column<int>(nullable: false),
                    Amount = table.Column<long>(nullable: false),
                    PAN = table.Column<string>(maxLength: 50, nullable: true),
                    MobileNumber = table.Column<string>(maxLength: 20, nullable: true),
                    NationalCode = table.Column<string>(maxLength: 20, nullable: true),
                    CompanyCode = table.Column<int>(nullable: false),
                    Desc = table.Column<string>(maxLength: 400, nullable: true),
                    TraceNo = table.Column<string>(maxLength: 50, nullable: true),
                    ReferenceNo = table.Column<string>(maxLength: 50, nullable: true),
                    BranchIndex = table.Column<string>(maxLength: 20, nullable: true),
                    RegionIndex = table.Column<string>(maxLength: 20, nullable: true),
                    RequestDate = table.Column<string>(maxLength: 20, nullable: true),
                    RequestTime = table.Column<string>(maxLength: 20, nullable: true),
                    TerminalType = table.Column<string>(maxLength: 10, nullable: true),
                    Sender = table.Column<string>(maxLength: 50, nullable: true),
                    ReceivedDt = table.Column<string>(maxLength: 50, nullable: true),
                    JwtToken = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectChargingTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectChargingTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_BaseDateTime",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_InsertDate",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_IsSuccess",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_RequestId",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_TransactionId",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectChargingTransactions_TransactionType",
                schema: "Transaction",
                table: "DirectChargingTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DirectChargingTransactions",
                schema: "Transaction");
        }
    }
}
