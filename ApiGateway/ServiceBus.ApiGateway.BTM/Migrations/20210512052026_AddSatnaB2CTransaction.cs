using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddSatnaB2CTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SatnaB2CTransactions",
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
                    Amount = table.Column<string>(maxLength: 50, nullable: true),
                    DetailType = table.Column<string>(maxLength: 50, nullable: true),
                    SourceAccount = table.Column<string>(maxLength: 50, nullable: true),
                    RecieverNameOrCompanyType = table.Column<string>(maxLength: 250, nullable: true),
                    RecieverFamilyNameOrCompanyName = table.Column<string>(maxLength: 250, nullable: true),
                    DestinationIban = table.Column<string>(maxLength: 50, nullable: true),
                    InstructionId = table.Column<string>(maxLength: 250, nullable: true),
                    RecieverNationalCode = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SatnaB2CTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SatnaB2CTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_BaseDateTime",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_CSatnaB2CTransactions_InsertDate",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_IsSuccess",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_RequestId",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_TransactionId",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_SatnaB2CTransactions_TransactionType",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                column: "TransactionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SatnaB2CTransactions",
                schema: "Transaction");
        }
    }
}
