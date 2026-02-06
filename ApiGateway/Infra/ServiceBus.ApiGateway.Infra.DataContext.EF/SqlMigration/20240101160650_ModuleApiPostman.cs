using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    /// <inheritdoc />
    public partial class ModuleApiPostman : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ModuleApiPostmans",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    ModuleApiId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiPostmans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ModuleApiPostmanItems",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleApiPostmanId = table.Column<long>(type: "bigint", nullable: false),
                    ItemBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleApiPostmanItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleApiPostmanItems_ModuleApiPostmans_ModuleApiPostmanId",
                        column: x => x.ModuleApiPostmanId,
                        principalTable: "ModuleApiPostmans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModuleApiPostmanItems_ModuleApiPostmanId",
                table: "ModuleApiPostmanItems",
                column: "ModuleApiPostmanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModuleApiPostmanItems");

            migrationBuilder.DropTable(
                name: "ModuleApiPostmans");
        }
    }
}
