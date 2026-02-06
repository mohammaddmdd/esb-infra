using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddHeartBeatTableAndUpdateJobTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "ReverseJobInfos",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "Notifications",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSendToQueue",
                schema: "dbo",
                table: "ArdPaymentInvoices",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HeartBeats",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastHearBeat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NodeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "TimeStamp", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeartBeats", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HeartBeats",
                schema: "Transaction");

            migrationBuilder.DropColumn(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "ReverseJobInfos");

            migrationBuilder.DropColumn(
                name: "IsSendToQueue",
                schema: "Transaction",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "IsSendToQueue",
                schema: "dbo",
                table: "ArdPaymentInvoices");
        }
    }
}
