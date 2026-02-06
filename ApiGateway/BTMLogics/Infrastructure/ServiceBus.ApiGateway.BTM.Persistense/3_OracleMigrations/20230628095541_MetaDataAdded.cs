using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class MetaDataAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "METADATA",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NCLOB",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
            name: "METADATA",
            schema: "TRANSACTION",
            table: "SATNAB2CTRANSACTIONS");

        }
    }
}
