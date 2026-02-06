using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddBcpTopupTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BcpTopupTransactions",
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
                    Sender = table.Column<string>(maxLength: 50, nullable: true),
                    JwtToken = table.Column<string>(maxLength: 500, nullable: true),
                    ProductId = table.Column<string>(maxLength: 10, nullable: true),
                    OperatorId = table.Column<int>(maxLength: 10, nullable: true),
                    PAN = table.Column<string>(maxLength: 50, nullable: true),
                    ChargeType = table.Column<int>(maxLength: 10, nullable: true),
                    Amount = table.Column<long>(maxLength: 50, nullable: true),
                    MobileNumber = table.Column<string>(maxLength: 20, nullable: true),
                    ChargeMobileNumber = table.Column<string>(maxLength: 20, nullable: true),
                    TopupType = table.Column<int>(maxLength: 10, nullable: true),
                    TraceNo = table.Column<string>(maxLength: 50, nullable: true),
                    ReferenceNo = table.Column<string>(maxLength: 50, nullable: true),
                    RequestDate = table.Column<string>(maxLength: 20, nullable: true),
                    RequestTime = table.Column<string>(maxLength: 20, nullable: true),
                    TerminalType = table.Column<string>(maxLength: 10, nullable: true),
                    TerminalCode = table.Column<string>(maxLength: 10, nullable: true),
                    ReceivedDt = table.Column<string>(maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BcpTopupTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BcpTopupTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_BaseDateTime",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_InsertDate",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_IsSuccess",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_RequestId",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_TransactionId",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_BcpTopupTransactions_TransactionType",
                schema: "Transaction",
                table: "BcpTopupTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BcpTopupTransactions",
                schema: "Transaction");
        }
    }
}
