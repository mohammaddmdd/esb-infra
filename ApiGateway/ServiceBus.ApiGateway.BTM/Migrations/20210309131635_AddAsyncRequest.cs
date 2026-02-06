using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddAsyncRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsyncRequests",
                schema: "Transaction",
                columns: table => new
                {
                    TrackerId = table.Column<string>(maxLength: 450, nullable: false),
                    TransactionIds = table.Column<string>(nullable: true),
                    State = table.Column<int>(nullable: false),
                    RegistrationDate = table.Column<DateTime>(nullable: false),
                    CompleteDate = table.Column<DateTime>(nullable: true),
                    CallbackUrl = table.Column<string>(nullable: true),
                    RequestId = table.Column<string>(maxLength: 500, nullable: true),
                    ClientId = table.Column<int>(nullable: false),
                    RequestZone = table.Column<byte>(nullable: false),
                    ModuleApiId = table.Column<int>(nullable: false),
                    ResponseBody = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsyncRequests", x => x.TrackerId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_ClientId",
                schema: "Transaction",
                table: "AsyncRequests",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_CompleteDate",
                schema: "Transaction",
                table: "AsyncRequests",
                column: "CompleteDate");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_ModuleApiId",
                schema: "Transaction",
                table: "AsyncRequests",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_RegistrationDate",
                schema: "Transaction",
                table: "AsyncRequests",
                column: "RegistrationDate");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_RequestId",
                schema: "Transaction",
                table: "AsyncRequests",
                column: "RequestId",
                unique: true,
                filter: "[RequestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncRequest_TrackerId",
                schema: "Transaction",
                table: "AsyncRequests",
                column: "TrackerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsyncRequests",
                schema: "Transaction");
        }
    }
}
