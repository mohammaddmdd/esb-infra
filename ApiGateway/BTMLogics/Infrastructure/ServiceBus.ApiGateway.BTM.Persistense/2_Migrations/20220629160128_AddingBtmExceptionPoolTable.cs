using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddingBtmExceptionPoolTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BTMExceptionPools",
                schema: "Transaction",
                columns: table => new
                {
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    CorrelationID = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BTMExceptionPools", x => x.RequestId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BTMExceptionPools",
                schema: "Transaction");
        }
    }
}
