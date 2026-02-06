using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class addEventBusTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventBusTopics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LastModifyDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventBusTopics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventBusTopicModuleApis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    EventBusTopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AcknowledgementStrategy = table.Column<int>(type: "int", nullable: false),
                    ProcessStrategy = table.Column<int>(type: "int", nullable: false),
                    MaxConcurrentRequest = table.Column<int>(type: "int", nullable: false),
                    IsBatch = table.Column<bool>(type: "bit", nullable: false),
                    MaxBatchTime = table.Column<int>(type: "int", nullable: false),
                    MaxBatchCount = table.Column<int>(type: "int", nullable: false),
                    WrapperMediatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventBusTopicModuleApis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventBusTopicModuleApis_EventBusTopics_EventBusTopicId",
                        column: x => x.EventBusTopicId,
                        principalTable: "EventBusTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventBusTopicModuleApis_Mediators_WrapperMediatorId",
                        column: x => x.WrapperMediatorId,
                        principalTable: "Mediators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventBusTopicModuleApis_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventBusTopicModuleApis_EventBusTopicId_ModuleApiId",
                table: "EventBusTopicModuleApis",
                columns: new[] { "EventBusTopicId", "ModuleApiId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventBusTopicModuleApis_ModuleApiId",
                table: "EventBusTopicModuleApis",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_EventBusTopicModuleApis_WrapperMediatorId",
                table: "EventBusTopicModuleApis",
                column: "WrapperMediatorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventBusTopicModuleApis");

            migrationBuilder.DropTable(
                name: "EventBusTopics");
        }
    }
}
