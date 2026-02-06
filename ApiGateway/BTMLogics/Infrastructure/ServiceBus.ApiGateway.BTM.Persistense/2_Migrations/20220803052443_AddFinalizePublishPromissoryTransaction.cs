using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddFinalizePublishPromissoryTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinalizePublishPromissoryTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaftehRequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SignedPdf = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentId = table.Column<long>(type: "bigint", nullable: true),
                    ClientInfo = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PromissoryId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MultiSignedPdf = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_FinalizePublishPromissoryTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalizePublishPromissoryTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_BaseDateTime",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_CreateDateTime",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_InsertDate",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_IsSuccess",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_PaymentId",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_PromissoryId",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "PromissoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_RequestId",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_RsCode",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_SaftehRequestId",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "SaftehRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_TransactionId",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryTransaction_TransactionType",
                schema: "Transaction",
                table: "FinalizePublishPromissoryTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinalizePublishPromissoryTransactions",
                schema: "Transaction");
        }
    }
}
