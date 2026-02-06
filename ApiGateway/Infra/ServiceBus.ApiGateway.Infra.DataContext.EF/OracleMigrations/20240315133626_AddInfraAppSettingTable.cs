using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddInfraAppSettingTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BANKVERSIONS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    USING_VERSION = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    BANK_NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.BankVersions", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "INFRAAPPSETTINGS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    PATH = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true),
                    ISENCRYPTED = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    DEFAULT_VALUE = table.Column<string>(type: "NCLOB", nullable: true),
                    APP_NAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    USING_VERSION = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.InfraAppSettings", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "INFRAAPPSETTINGVALUES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    BANK_NAME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    VALUE = table.Column<string>(type: "NCLOB", nullable: true),
                    NODE_KEY = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    INFRAAPPSETTINGID = table.Column<string>(type: "NVARCHAR2(40)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.InfraAppSettingValues", x => x.ID);
                    table.ForeignKey(
                        name: "FK_INFRAAPPSETTINGVALUES_INFRAAPPSETTINGS_INFRAAPPSETTINGID",
                        column: x => x.INFRAAPPSETTINGID,
                        principalSchema: "DBO",
                        principalTable: "INFRAAPPSETTINGS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Id_UsingVersion_BankName",
                schema: "DBO",
                table: "BANKVERSIONS",
                columns: new[] { "ID", "USING_VERSION", "BANK_NAME" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Path_AppName_Using_Version",
                schema: "DBO",
                table: "INFRAAPPSETTINGS",
                columns: new[] { "PATH", "APP_NAME", "USING_VERSION" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InfraAppSettingId_BankName_NodeKey",
                schema: "DBO",
                table: "INFRAAPPSETTINGVALUES",
                columns: new[] { "INFRAAPPSETTINGID", "BANK_NAME", "NODE_KEY" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BANKVERSIONS",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "INFRAAPPSETTINGVALUES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "INFRAAPPSETTINGS",
                schema: "DBO");
        }
    }
}
