using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    /// <inheritdoc />
    public partial class AddDublicateMsgToAmQueue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DuplicateMsgCheckingInterval",
                table: "AMQueues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "EnableCheckingDuplicateMsg",
                table: "AMQueues",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DuplicateMsgCheckingInterval",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "EnableCheckingDuplicateMsg",
                table: "AMQueues");
        }
    }
}
