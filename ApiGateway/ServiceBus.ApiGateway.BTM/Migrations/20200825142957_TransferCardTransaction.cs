using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class TransferCardTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransferCardTransactions",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    IsSuccess = table.Column<bool>(nullable: false),
                    TransactionType = table.Column<int>(nullable: false),
                    RequestZone = table.Column<int>(nullable: false),
                    RsCode = table.Column<int>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    TrackingNumber = table.Column<string>(maxLength: 250, nullable: true),
                    CardHolderName = table.Column<string>(nullable: true),
                    EncryptSourcePAN = table.Column<string>(nullable: true),
                    HashSourcePAN = table.Column<string>(nullable: true),
                    MaskSourcePAN = table.Column<string>(nullable: true),
                    MaskDestinationPAN = table.Column<string>(nullable: true),
                    EncryptDestinationPAN = table.Column<string>(nullable: true),
                    HashDestinationPAN = table.Column<string>(nullable: true),
                    Amount = table.Column<long>(nullable: false),
                    SecurityControl = table.Column<string>(nullable: true),
                    SpecialNumber = table.Column<string>(nullable: true),
                    ApprovalCode = table.Column<string>(nullable: true),
                    SourceAddress = table.Column<string>(nullable: true),
                    Localization = table.Column<int>(nullable: false),
                    AcceptorCode = table.Column<string>(nullable: true),
                    TerminalNumber = table.Column<string>(nullable: true),
                    TerminalType = table.Column<string>(nullable: true),
                    ShaparakTID = table.Column<string>(nullable: true),
                    SeqNumber = table.Column<int>(nullable: false),
                    RefrenceNumber = table.Column<string>(nullable: true),
                    AdditionalResponseData = table.Column<string>(nullable: true),
                    TransactionDate = table.Column<DateTime>(nullable: true),
                    RegistrationDate = table.Column<DateTime>(nullable: true),
                    SecurityFactor = table.Column<string>(nullable: true),
                    Error = table.Column<string>(nullable: true),
                    AutoVerify = table.Column<bool>(nullable: false),
                    IsShaparak = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferCardTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferCardTransactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_AutoVerify",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "AutoVerify");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_InsertDate",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_IsShaparak",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "IsShaparak");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_RegistrationDate",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "RegistrationDate");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_TrackingNumber",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "TrackingNumber");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransactions_TransactionId",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCardTransaction_TransactionType",
                schema: "Transaction",
                table: "TransferCardTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_ChargingTransaction_Multi",
                schema: "Transaction",
                table: "TransferCardTransactions",
                columns: new[] { "TrackingNumber", "RegistrationDate" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransferCardTransactions",
                schema: "Transaction");
        }
    }
}
