using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddRequestBodyLogStateAndResponseBodyLogStateFieldsToModuleApiAndModuleApiStepTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("update DBO.MODULEAPIS set \"Log_State\"=1");

			migrationBuilder.AlterColumn<int>(
				name: "Log_State",
				schema: "DBO",
				table: "MODULEAPIS",
				type: "NUMBER(10)",
				nullable: false,
				defaultValue: 1,
				oldClrType: typeof(int),
				oldType: "NUMBER(10)",
				oldDefaultValue: 0);

			migrationBuilder.AddColumn<int>(
                name: "Request_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Response_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPISTEPS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Request_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Response_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPIS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Request_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPISTEPS");

            migrationBuilder.DropColumn(
                name: "Response_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPISTEPS");

            migrationBuilder.DropColumn(
                name: "Request_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPIS");

            migrationBuilder.DropColumn(
                name: "Response_Body_Log_State",
                schema: "DBO",
                table: "MODULEAPIS");

			migrationBuilder.AlterColumn<int>(
				name: "Log_State",
				schema: "DBO",
				table: "MODULEAPIS",
				type: "NUMBER(10)",
				nullable: false,
				defaultValue: 0,
				oldClrType: typeof(int),
				oldType: "NUMBER(10)",
				oldDefaultValue: 1);
		}
    }
}
