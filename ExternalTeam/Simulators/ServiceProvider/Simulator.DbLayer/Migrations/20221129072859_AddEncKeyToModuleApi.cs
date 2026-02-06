using Microsoft.EntityFrameworkCore.Migrations;

namespace Simulator.DbLayer.Migrations
{
    public partial class AddEncKeyToModuleApi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApiKey_Area_AreaId",
                schema: "Simulator",
                table: "ApiKey");

            migrationBuilder.AddColumn<string>(
                name: "EncryptionKind",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralKey",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrivateKey",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrivateKeyPem",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicKey",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicKeyPem",
                schema: "Simulator",
                table: "ModuleApi",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlainText",
                schema: "Simulator",
                table: "Condition",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "ApiKey",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApiKey_Area_AreaId",
                schema: "Simulator",
                table: "ApiKey",
                column: "AreaId",
                principalSchema: "Simulator",
                principalTable: "Area",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApiKey_Area_AreaId",
                schema: "Simulator",
                table: "ApiKey");

            migrationBuilder.DropColumn(
                name: "EncryptionKind",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "GeneralKey",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "PrivateKey",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "PrivateKeyPem",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "PublicKey",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "PublicKeyPem",
                schema: "Simulator",
                table: "ModuleApi");

            migrationBuilder.DropColumn(
                name: "PlainText",
                schema: "Simulator",
                table: "Condition");

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                schema: "Simulator",
                table: "ApiKey",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ApiKey_Area_AreaId",
                schema: "Simulator",
                table: "ApiKey",
                column: "AreaId",
                principalSchema: "Simulator",
                principalTable: "Area",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
