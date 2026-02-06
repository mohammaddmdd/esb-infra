using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddingTableModuleApiStepClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CLIENTACCESSKIND",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MODULEAPISTEPCLIENTS",
                schema: "DBO",
                columns: table => new
                {
                    MODULEAPISTEPID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UPDATEDAT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    CREATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDBY = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VERSION = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ModuleApiStepClients", x => new { x.MODULEAPISTEPID, x.CLIENTID });
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPCLIENTS_CLIENTS_CLIENTID",
                        column: x => x.CLIENTID,
                        principalSchema: "DBO",
                        principalTable: "CLIENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MODULEAPISTEPCLIENTS_MODULEAPISTEPS_MODULEAPISTEPID",
                        column: x => x.MODULEAPISTEPID,
                        principalSchema: "DBO",
                        principalTable: "MODULEAPISTEPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });


            migrationBuilder.CreateIndex(
                name: "IX_MODULEAPISTEPCLIENTS_CLIENTID",
                schema: "DBO",
                table: "MODULEAPISTEPCLIENTS",
                column: "CLIENTID");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MODULEAPISTEPCLIENTS",
                schema: "DBO");

            migrationBuilder.DropColumn(
                name: "CLIENTACCESSKIND",
                schema: "DBO",
                table: "MODULEAPISTEPS");
        }
    }
}
