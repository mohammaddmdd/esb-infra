using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class Add_PayFacilityTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayFacilityTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FacilityType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    BankAccount = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_PayFacilityTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PayFacilityTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_BankAccount",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "BankAccount");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_BaseDateTime",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_CreateDateTime",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_FacilityType",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "FacilityType");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_InsertDate",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_IsSuccess",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_RequestId",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_RsCode",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "RsCode");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_TransactionId",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_TransactionType",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_UserId",
                schema: "Transaction",
                table: "PayFacilityTransactions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayFacilityTransactions",
                schema: "Transaction");
        }
    }
}
