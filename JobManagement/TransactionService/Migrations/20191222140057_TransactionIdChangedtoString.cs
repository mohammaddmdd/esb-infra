using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class TransactionIdChangedtoString : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                schema: "Transaction",
                table: "Transactions",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "Transaction",
                table: "Transactions",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                schema: "Transaction",
                table: "Transactions",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.AlterColumn<Guid>(
                name: "TransactionId",
                schema: "Transaction",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                schema: "Transaction",
                table: "Transactions",
                column: "TransactionId");
        }
    }
}
