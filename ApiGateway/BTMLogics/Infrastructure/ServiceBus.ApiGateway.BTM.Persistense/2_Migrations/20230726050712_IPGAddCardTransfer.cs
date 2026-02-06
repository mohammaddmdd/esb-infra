using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class IPGAddCardTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DestinationZone",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FlowIndex",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "InsertDate",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsSuccess",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequestZone",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RsCode",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "TotalAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "IPGTransferCardDetails",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceNumber = table.Column<long>(type: "bigint", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SwitchTerminalType = table.Column<long>(type: "bigint", nullable: true),
                    SwitchOriginalTerminalType = table.Column<long>(type: "bigint", nullable: true),
                    DesCardName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MaskDestinationPAN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EncryptDestinationPAN = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HashDestinationPAN = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransferKind = table.Column<int>(type: "int", nullable: true),
                    TransferFromDesc = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TransferToDesc = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ClientIp = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IpgTransactionId = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    RequestZone = table.Column<int>(type: "int", nullable: true),
                    DestinationZone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BaseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndPointAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlowIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPGTransferCardDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IPGTransferCardDetails_IPGTransactions_IpgTransactionId",
                        column: x => x.IpgTransactionId,
                        principalSchema: "Transaction",
                        principalTable: "IPGTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IPGTransferCardDetails_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transaction",
                        principalTable: "Transactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_BaseDateTime",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "BaseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_EncryptDestinationPAN",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "EncryptDestinationPAN");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_HashDestinationPAN",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "HashDestinationPAN");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_RefDateType",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                columns: new[] { "ReferenceNumber", "TransactionDate", "TransactionType" });

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_ReferenceNumber",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_RequestId",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_TransactionId",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCard_TransactionType",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_IPGTransferCardDetails_IpgTransactionId",
                schema: "Transaction",
                table: "IPGTransferCardDetails",
                column: "IpgTransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_IPGCardInfoDetails_Transactions_TransactionId",
                schema: "Transaction",
                table: "IPGCardInfoDetails",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IPGCardInfoDetails_Transactions_TransactionId",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropTable(
                name: "IPGTransferCardDetails",
                schema: "Transaction");

            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "DestinationZone",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "EndPointAddress",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "FlowIndex",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "InsertDate",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "IsSuccess",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "RequestZone",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "RsCode",
                schema: "Transaction",
                table: "IPGCardInfoDetails");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                schema: "Transaction",
                table: "GroupPaymentTransactions");
        }
    }
}
