using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.sqlmigration
{
    public partial class StaticValueTableAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StaticValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    ModuleId = table.Column<int>(type: "int", nullable: true),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    SubscriptionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.StaticValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaticValues_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StaticValues_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StaticValues_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StaticValues_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_StaticValues_ClientId",
                table: "StaticValues",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticValues_ModuleApiId",
                table: "StaticValues",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticValues_ModuleId",
                table: "StaticValues",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticValues_SubscriptionId",
                table: "StaticValues",
                column: "SubscriptionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaticValues");
        }
    }
}
