using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddAsyncInquiry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsyncInquiry",
                schema: "Transaction",
                columns: table => new
                {
                    TrackerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CallbackUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ExecutorZone = table.Column<string>(type: "nvarchar(25)", nullable: true),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    MaxTryTime = table.Column<int>(type: "int", nullable: false),
                    RetryableRsCodes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AsyncQAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QueueRequest = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsyncInquiry", x => x.TrackerId);
                });

            migrationBuilder.CreateTable(
                name: "AsyncInquiryDetail",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefId = table.Column<int>(type: "int", maxLength: 500, nullable: false),
                    RequestBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RsCode = table.Column<int>(type: "int", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    LastTryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AsyncInquiryId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsyncInquiryDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsyncInquiryDetail_AsyncInquiry_AsyncInquiryId",
                        column: x => x.AsyncInquiryId,
                        principalSchema: "Transaction",
                        principalTable: "AsyncInquiry",
                        principalColumn: "TrackerId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_ClientId",
                schema: "Transaction",
                table: "AsyncInquiry",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_CompleteDate",
                schema: "Transaction",
                table: "AsyncInquiry",
                column: "CompleteDate");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_ModuleApiId",
                schema: "Transaction",
                table: "AsyncInquiry",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_RegistrationDate",
                schema: "Transaction",
                table: "AsyncInquiry",
                column: "RegistrationDate");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_RequestId",
                schema: "Transaction",
                table: "AsyncInquiry",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_TrackerId",
                schema: "Transaction",
                table: "AsyncInquiry",
                column: "TrackerId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryDetail_AsyncInquiryId",
                schema: "Transaction",
                table: "AsyncInquiryDetail",
                column: "AsyncInquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequestDetail_RefId",
                schema: "Transaction",
                table: "AsyncInquiryDetail",
                column: "RefId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsyncInquiryDetail",
                schema: "Transaction");

            migrationBuilder.DropTable(
                name: "AsyncInquiry",
                schema: "Transaction");
        }
    }
}
