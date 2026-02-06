using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddShaparakFieldsToSatnaTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Error",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "DateTime2(3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShaparakReferenceNumber",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShaparakTrackingNumber",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "Error",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "ShaparakReferenceNumber",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "ShaparakTrackingNumber",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Transaction",
                table: "SatnaTransactions");
        }
    }
}
