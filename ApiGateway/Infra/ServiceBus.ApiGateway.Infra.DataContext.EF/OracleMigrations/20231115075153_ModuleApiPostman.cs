using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class ModuleApiPostman : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MODULEAPIPOSTMANS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    MODULEID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPIPOSTMANS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MODULEAPIPOSTMANITEMS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    MODULEAPIPOSTMANID = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ITEMBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    TITLE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULEAPIPOSTMANITEMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MODULEAPIPOSTMANITEMS_MODULEAPIPOSTMANS_MODULEAPIPOSTMANID",
                        column: x => x.MODULEAPIPOSTMANID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPIPOSTMANS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPIPOSTMANITEMS_MODULEAPIPOSTMANID",
                schema: "DBO",
                table: "MODULEAPIPOSTMANITEMS",
                column: "MODULEAPIPOSTMANID");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MODULEAPIPOSTMANITEMS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "MODULEAPIPOSTMANS",
                schema: "DBO");
        }
    }
}
