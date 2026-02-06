using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddFailedReverseJobInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FailedReverseJobInfos",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsertDate = table.Column<DateTime>(nullable: false),
                    TransactionId = table.Column<string>(maxLength: 450, nullable: true),
                    RetryCount = table.Column<int>(nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    ModuleId = table.Column<int>(nullable: true),
                    ModuleApiId = table.Column<int>(nullable: true),
                    EsbRequestZone = table.Column<string>(maxLength: 20, nullable: true),
                    RequestUrl = table.Column<string>(maxLength: 500, nullable: true),
                    RequestId = table.Column<string>(maxLength: 500, nullable: true),
                    Status = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FailedReverseJobInfos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_InsertDate",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_ModuleApiId",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "ModuleApiId",
                filter: "[ModuleApiId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_ModuleId",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "ModuleId",
                filter: "[ModuleId] != 0");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_RequestId",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_RetryCount",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "RetryCount");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_Status",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_FailedReverseJobInfo_TransactionId",
                schema: "Transaction",
                table: "FailedReverseJobInfos",
                column: "TransactionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FailedReverseJobInfos",
                schema: "Transaction");
        }
    }
}
