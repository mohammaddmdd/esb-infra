using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddEndpointLogsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EndpointRequestLogs",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ResponseDateTime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    EsbRequestZone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HttpStatusCode = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.EndPointRequestLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_HttpStatusCode",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                column: "HttpStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_Id",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                column: "Id",
                unique: true)
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_ModuleApiId",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_RequestId",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EndPointRequestLog_ResponseDateTime",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                column: "ResponseDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_RequestLog_ClientId",
                schema: "Transaction",
                table: "EndpointRequestLogs",
                column: "ClientId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EndpointRequestLogs",
                schema: "Transaction");
        }
    }
}
