using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class RemoveColumnsFromBlockCredit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BLOCKENDDATE",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "CREATIONDATE",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "UNIQUEID",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BLOCKENDDATE",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CREATIONDATE",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                type: "TIMESTAMP(7)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UNIQUEID",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
