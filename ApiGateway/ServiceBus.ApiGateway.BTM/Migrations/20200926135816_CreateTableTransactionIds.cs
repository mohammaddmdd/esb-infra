using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class CreateTableTransactionIds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionIds",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 450, nullable: false),
                    InsertDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionIds", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionId_InsertDate",
                schema: "Transaction",
                table: "TransactionIds",
                column: "InsertDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionIds",
                schema: "Transaction");
        }
    }
}
