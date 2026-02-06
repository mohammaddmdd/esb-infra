using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddAtiveDateTimeToClientIp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ACTIVEFROM",
                schema: "DBO",
                table: "CLIENTIPS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ACTIVEUNTIL",
                schema: "DBO",
                table: "CLIENTIPS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ACTIVEFROM",
                schema: "DBO",
                table: "CLIENTIPS");

            migrationBuilder.DropColumn(
                name: "ACTIVEUNTIL",
                schema: "DBO",
                table: "CLIENTIPS");
        }
    }
}
