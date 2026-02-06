using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    public partial class BankBinsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BANKBINS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    BIN = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FANAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    ENNAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BANKBINS", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankBin_Bin",
                schema: "DBO",
                table: "BANKBINS",
                column: "BIN",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BANKBINS",
                schema: "DBO");
        }
    }
}
