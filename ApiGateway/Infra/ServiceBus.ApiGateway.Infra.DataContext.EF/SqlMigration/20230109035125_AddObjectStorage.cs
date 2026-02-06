using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddObjectStorage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UsingVersion",
                table: "ModuleApiSteps",
                type: "varchar(10)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsingVersion",
                table: "Mediators",
                type: "varchar(10)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Path = table.Column<string>(type: "varchar(500)", nullable: false),
                    Filename = table.Column<string>(type: "varchar(100)", nullable: false),
                    VersionIndex = table.Column<int>(type: "int", nullable: false),
                    VersionFile = table.Column<string>(type: "varchar(20)", nullable: true),
                    IsLatestVersion = table.Column<bool>(type: "bit", nullable: false),
                    Base64File = table.Column<string>(type: "varchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.File", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_File_Path_Filename_Version",
                table: "Files",
                columns: new[] { "Path", "Filename", "VersionFile" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsingVersion",
                table: "ModuleApiSteps");

            migrationBuilder.DropColumn(
                name: "UsingVersion",
                table: "Mediators");

            migrationBuilder.DropTable(
                name: "Files");
        }
    }
}
