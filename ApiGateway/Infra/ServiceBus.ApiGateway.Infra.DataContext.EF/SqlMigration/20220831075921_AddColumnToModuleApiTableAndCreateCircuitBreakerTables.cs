using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddColumnToModuleApiTableAndCreateCircuitBreakerTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CircuitBreakerFailingHttpStatusCodes",
                table: "ModuleApis",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CircuitBreakerFailureTreshholdOnClosedState",
                table: "ModuleApis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds",
                table: "ModuleApis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsCircuitBreakerActive",
                table: "ModuleApis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CircuitbreakeStateChangeHistorys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CircuitState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CircuitBreaker = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CircuiteId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastChangeState = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReporterNodeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FailureCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FailureContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    circuitBreakerStateChanger = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CircuitbreakeStateChangeHistorys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CurrentCircuitBreakerStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CircuitId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BrokenMediator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReporterNodeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CircuitState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FailureCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FailureContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    circuitBreakerStateChanger = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrentCircuitBreakerStates", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CircuitbreakeStateChangeHistorys");

            migrationBuilder.DropTable(
                name: "CurrentCircuitBreakerStates");

            migrationBuilder.DropColumn(
                name: "CircuitBreakerFailingHttpStatusCodes",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "CircuitBreakerFailureTreshholdOnClosedState",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds",
                table: "ModuleApis");

            migrationBuilder.DropColumn(
                name: "IsCircuitBreakerActive",
                table: "ModuleApis");
        }
    }
}
