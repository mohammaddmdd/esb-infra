using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class addRegistrationDateToPaya : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "REGISTRATIONDATE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "TIMESTAMP",
                maxLength: 9,
                nullable: true);           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "REGISTRATIONDATE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS");
        }
    }
}
