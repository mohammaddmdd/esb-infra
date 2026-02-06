using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    /// <inheritdoc />
    public partial class AddTableRefNumSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReferenceNumberSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Lastnumber = table.Column<long>(type: "bigint", nullable: true),
                    ReserveCount = table.Column<int>(type: "int", nullable: false),
                    StartNumber = table.Column<long>(type: "bigint", nullable: true),
                    EndNumber = table.Column<long>(type: "bigint", nullable: true),
                    Seed = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ReferenceNumberSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IsActive",
                table: "ReferenceNumberSettings",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceNumberSetting_Name",
                table: "ReferenceNumberSettings",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReferenceNumberSettings");
        }
    }
}
