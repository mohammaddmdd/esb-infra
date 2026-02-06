using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIndexesToHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_HISTORIES_DATE",
                schema: "DBO",
                table: "HISTORIES",
                column: "DATE");

            migrationBuilder.CreateIndex(
                name: "IX_HISTORIES_ENTITYTYPE",
                schema: "DBO",
                table: "HISTORIES",
                column: "ENTITYTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_HISTORIES_USERID",
                schema: "DBO",
                table: "HISTORIES",
                column: "USERID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HISTORIES_DATE",
                schema: "DBO",
                table: "HISTORIES");

            migrationBuilder.DropIndex(
                name: "IX_HISTORIES_ENTITYTYPE",
                schema: "DBO",
                table: "HISTORIES");

            migrationBuilder.DropIndex(
                name: "IX_HISTORIES_USERID",
                schema: "DBO",
                table: "HISTORIES");
        }
    }
}
