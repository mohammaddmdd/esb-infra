using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddTransactionFailedOverQueueTableAndColumnsOnRequestLogAndModuleApi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResponseRsCode",
                table: "RequestLogs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RsCodePath",
                table: "ModuleApis",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);


            migrationBuilder.CreateTable(
                name: "TransactionsFailedToProcessOverQueues",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchTransaction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ExecuterZone = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TransactionKinds = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CorrelationId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.TransactionsFailedToProcessOverQueues", x => x.Id);
                });


            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_CorrelationId",
                table: "TransactionsFailedToProcessOverQueues",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_ExecuterZone",
                table: "TransactionsFailedToProcessOverQueues",
                column: "ExecuterZone");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_InsertDate",
                table: "TransactionsFailedToProcessOverQueues",
                column: "InsertDate");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_RequestId",
                table: "TransactionsFailedToProcessOverQueues",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsFailedToProcess_TransactionId",
                table: "TransactionsFailedToProcessOverQueues",
                column: "TransactionId");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.DropTable(
                name: "TransactionsFailedToProcessOverQueues");

            migrationBuilder.DropColumn(
                name: "ResponseRsCode",
                table: "RequestLogs");

            migrationBuilder.DropColumn(
                name: "RsCodePath",
                table: "ModuleApis");
        }
    }
}
