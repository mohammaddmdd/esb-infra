using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class TransactionStory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionStories",
                schema: "Transaction",
                columns: table => new
                {
                    TransactionId = table.Column<string>(nullable: false),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    RequestId = table.Column<string>(nullable: true),
                    RsCode = table.Column<int>(nullable: true),
                    ResponseBody = table.Column<string>(nullable: true),
                    ClientId = table.Column<int>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionStories", x => x.TransactionId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionStories",
                schema: "Transaction");
        }
    }
}
