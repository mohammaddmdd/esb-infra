using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class TableRelationsRemoved : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArdTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CancelTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CoreTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "CoreTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CoreTransactions_TransactionId",
                schema: "Transaction",
                table: "CoreTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CancelTransactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ArdTransactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "Transaction",
                table: "CoreTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "Transaction",
                table: "CancelTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "Transaction",
                table: "ArdTransactions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TransactionId",
                schema: "Transaction",
                table: "CoreTransactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TransactionId",
                schema: "Transaction",
                table: "CancelTransactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_CoreTransactions_TransactionId",
                schema: "Transaction",
                table: "CoreTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CancelTransactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ArdTransactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "TransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArdTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "ArdTransactions",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CancelTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "CancelTransactions",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CoreTransactions_Transactions_TransactionId",
                schema: "Transaction",
                table: "CoreTransactions",
                column: "TransactionId",
                principalSchema: "Transaction",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
