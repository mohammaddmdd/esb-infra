using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddTransactionQueueColumnToModuleApiTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TRANSACTIONQUEUE",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.DropColumn(
                name: "TRANSACTIONQUEUE",
                schema: "DBO",
                table: "MODULEAPIS");

          
        }
    }
}
