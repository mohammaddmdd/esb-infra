using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class EditBlockCreditTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "BlockType",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_BlockType",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                column: "BlockType");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropIndex(
                name: "IX_BlockCreditTransaction_BlockType",
                schema: "Transaction",
                table: "BlockCreditTransactions");

            migrationBuilder.DropColumn(
                name: "BlockType",
                schema: "Transaction",
                table: "BlockCreditTransactions");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                schema: "Transaction",
                table: "BlockCreditTransactions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }
    }
}
