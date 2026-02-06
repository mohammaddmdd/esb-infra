using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddDublicateMsgToAmQueue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DUPLICATEMSGCHECKINGINTERVAL",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "ENABLECHECKINGDUPLICATEMSG",
                schema: "DBO",
                table: "AMQUEUES",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DUPLICATEMSGCHECKINGINTERVAL",
                schema: "DBO",
                table: "AMQUEUES");

            migrationBuilder.DropColumn(
                name: "ENABLECHECKINGDUPLICATEMSG",
                schema: "DBO",
                table: "AMQUEUES");
        }
    }
}
