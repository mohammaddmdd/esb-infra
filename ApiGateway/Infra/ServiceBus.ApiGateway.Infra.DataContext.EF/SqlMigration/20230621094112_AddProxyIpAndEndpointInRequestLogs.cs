using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddProxyIpAndEndpointInRequestLogs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProxyEndPointUrl",
                table: "RequestLogs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProxyIp",
                table: "RequestLogs",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "ProxyEndPointUrl",
                table: "RequestLogs");

            migrationBuilder.DropColumn(
                name: "ProxyIp",
                table: "RequestLogs");

        }
    }
}
