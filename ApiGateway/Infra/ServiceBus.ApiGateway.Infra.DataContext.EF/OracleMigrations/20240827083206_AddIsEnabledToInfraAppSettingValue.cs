using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIsEnabledToInfraAppSettingValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InfraAppSettingId_BankName_NodeKey",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES");

            migrationBuilder.AddColumn<bool>(
                name: "ISENABLED",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_InfraAppSettingId_BankName_NodeKey",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                columns: new[] { "INFRAAPPSETTINGID", "BANK_NAME", "NODE_KEY" },
                unique: true,
                filter: "\"NODE_KEY\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InfraAppSettingId_BankName_NodeKey",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES");

            migrationBuilder.DropColumn(
                name: "ISENABLED",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES");

            migrationBuilder.CreateIndex(
                name: "IX_InfraAppSettingId_BankName_NodeKey",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                columns: new[] { "INFRAAPPSETTINGID", "BANK_NAME", "NODE_KEY" },
                unique: true);
        }
    }
}
