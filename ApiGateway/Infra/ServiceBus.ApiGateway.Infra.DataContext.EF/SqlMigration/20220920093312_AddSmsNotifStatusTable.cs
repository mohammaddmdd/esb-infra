using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddSmsNotifStatusTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SmsNotifStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    Zone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActiveSms = table.Column<bool>(type: "bit", nullable: false),
                    IsActiveNotif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsNotifStatus", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotifStatus_ClientId",
                table: "SmsNotifStatus",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotifStatus_MobileNumber",
                table: "SmsNotifStatus",
                column: "MobileNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotifStatus_RequestId",
                table: "SmsNotifStatus",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotifStatus_Zone",
                table: "SmsNotifStatus",
                column: "Zone");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SmsNotifStatus");
        }
    }
}
