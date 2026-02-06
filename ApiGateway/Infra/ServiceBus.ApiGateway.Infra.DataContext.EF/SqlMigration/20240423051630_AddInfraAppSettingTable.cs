using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    /// <inheritdoc />
    public partial class AddInfraAppSettingTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AcceptVersion",
                table: "ModuleApiPostmanItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientId",
                table: "EventBusTopics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseSchemaRegistry",
                table: "EventBusTopics",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "BankVersions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Using_Version = table.Column<long>(type: "bigint", nullable: false),
                    Bank_Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.BankVersions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InfraAppSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Path = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsEncrypted = table.Column<bool>(type: "bit", nullable: false),
                    Default_Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    App_Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Using_Version = table.Column<long>(type: "bigint", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.InfraAppSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InfraAppSettingValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Bank_Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Node_Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    InfraAppSettingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.InfraAppSettingValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InfraAppSettingValues_InfraAppSettings_InfraAppSettingId",
                        column: x => x.InfraAppSettingId,
                        principalTable: "InfraAppSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Id_UsingVersion_Name",
                table: "BankVersions",
                columns: new[] { "Id", "Using_Version", "Bank_Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Path_AppName_UsingVersion",
                table: "InfraAppSettings",
                columns: new[] { "Path", "App_Name", "Using_Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InfraAppSettingId_BankName_NodeKey",
                table: "InfraAppSettingValues",
                columns: new[] { "InfraAppSettingId", "Bank_Name", "Node_Key" },
                unique: true,
                filter: "[Node_Key] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankVersions");

            migrationBuilder.DropTable(
                name: "InfraAppSettingValues");

            migrationBuilder.DropTable(
                name: "InfraAppSettings");

            migrationBuilder.DropColumn(
                name: "AcceptVersion",
                table: "ModuleApiPostmanItems");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "EventBusTopics");

            migrationBuilder.DropColumn(
                name: "UseSchemaRegistry",
                table: "EventBusTopics");
        }
    }
}
