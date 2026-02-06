using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.sqlmigration
{
    public partial class AppSettingsTablesAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Group = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsEncrypted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AppSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiAppSettings",
                columns: table => new
                {
                    AppSettingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ModuleApiAppSettings", x => new { x.AppSettingId, x.ModuleApiId });
                    table.ForeignKey(
                        name: "FK_ModuleApiAppSettings_AppSettings_AppSettingId",
                        column: x => x.AppSettingId,
                        principalTable: "AppSettings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ModuleApiAppSettings_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiAppSettings_ModuleApiId",
                table: "ModuleApiAppSettings",
                column: "ModuleApiId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModuleApiAppSettings");

            migrationBuilder.DropTable(
                name: "AppSettings");
        }
    }
}
