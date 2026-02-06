using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddShaparakFieldsToSatnaTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NCLOB",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ERROR",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NCLOB",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "REGISTRATIONDATE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "TIMESTAMP",
                maxLength: 9,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SHAPARAKREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SHAPARAKTRACKINGNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "STATUS",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ERROR",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "REGISTRATIONDATE",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "SHAPARAKREFERENCENUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "SHAPARAKTRACKINGNUMBER",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "STATUS",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");
        }
    }
}
