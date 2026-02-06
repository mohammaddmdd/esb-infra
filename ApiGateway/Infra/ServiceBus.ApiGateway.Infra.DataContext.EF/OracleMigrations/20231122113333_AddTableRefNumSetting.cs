using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddTableRefNumSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "REFERENCENUMBERSETTINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    LASTNUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    RESERVECOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    STARTNUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    ENDNUMBER = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    SEED = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    ISACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    LASTUPDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ReferenceNumberSettings", x => x.ID);
                });
           
            migrationBuilder.CreateIndex(
                name: "IX_IsActive",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                column: "ISACTIVE");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceNumberSetting_Name",
                schema: "DBO",
                table: "REFERENCENUMBERSETTINGS",
                column: "NAME",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "REFERENCENUMBERSETTINGS",
                schema: "DBO");

        }
    }
}
