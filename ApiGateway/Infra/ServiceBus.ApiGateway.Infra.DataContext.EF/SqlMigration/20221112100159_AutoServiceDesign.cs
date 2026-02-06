using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AutoServiceDesign : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ModuleApiProps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(250)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ModuleApiId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiProps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiProps_ModuleApis_ModuleApiId",
                        column: x => x.ModuleApiId,
                        principalTable: "ModuleApis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiStepDataMapping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    MappingArea = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Headers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentArray = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HttpStatusCode = table.Column<int>(type: "int", maxLength: 20, nullable: true),
                    ModuleApiStepId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiStepDataMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiStepDataMapping_ModuleApiSteps_ModuleApiStepId",
                        column: x => x.ModuleApiStepId,
                        principalTable: "ModuleApiSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiStepDecisions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Index = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Kind = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Parameter = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ParamType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    GotoIndex = table.Column<int>(type: "int", nullable: true),
                    Response = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HttpStatusCode = table.Column<int>(type: "int", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModuleApiStepId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiStepDecisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiStepDecisions_ModuleApiSteps_ModuleApiStepId",
                        column: x => x.ModuleApiStepId,
                        principalTable: "ModuleApiSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiStepPropMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ValuePlace = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PropName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PropValuePaths = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModuleApiStepId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiStepPropMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiStepPropMappings_ModuleApiSteps_ModuleApiStepId",
                        column: x => x.ModuleApiStepId,
                        principalTable: "ModuleApiSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiProps_ModuleApiId",
                table: "ModuleApiProps",
                column: "ModuleApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiStepDataMapping_ModuleApiStepId",
                table: "ModuleApiStepDataMapping",
                column: "ModuleApiStepId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiStepDecisions_ModuleApiStepId",
                table: "ModuleApiStepDecisions",
                column: "ModuleApiStepId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiStepPropMappings_ModuleApiStepId",
                table: "ModuleApiStepPropMappings",
                column: "ModuleApiStepId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModuleApiProps");

            migrationBuilder.DropTable(
                name: "ModuleApiStepDataMapping");

            migrationBuilder.DropTable(
                name: "ModuleApiStepDecisions");

            migrationBuilder.DropTable(
                name: "ModuleApiStepPropMappings");
        }
    }
}
