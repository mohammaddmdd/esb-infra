using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class FinalizePromissoryV3Transactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinalizePromissoryV3Transactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaftehRequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SignedIssuePdf = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentId = table.Column<long>(type: "bigint", nullable: true),
                    ClientInfo = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PromissoryId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MultiSignedIssuePdf = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalizePromissoryV3Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalizePromissoryV3Transactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_BaseDateTime",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_CreateDateTime",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_InsertDate",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_IsSuccess",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_PaymentId",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_PromissoryId",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "PromissoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_RequestId",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_RsCode",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_SaftehRequestId",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "SaftehRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_TransactionId",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalizePromissoryV3Transaction_TransactionType",
                schema: "Transaction",
                table: "FinalizePromissoryV3Transactions",
                column: "TransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinalizePromissoryV3Transactions",
                schema: "Transaction");
        }
    }
}
