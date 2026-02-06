using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    public partial class AddProxyIpAndEndpointInRequestLogs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PROXYENDPOINTURL",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PROXYIP",
                schema: "DBO",
                table: "REQUESTLOGS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PROXYENDPOINTURL",
                schema: "DBO",
                table: "REQUESTLOGS");

            migrationBuilder.DropColumn(
                name: "PROXYIP",
                schema: "DBO",
                table: "REQUESTLOGS");
        }
    }
}
