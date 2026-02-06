using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class ModifyMaxLengthManyTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IncomingName",
                table: "TransformHeader",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "StaticHeader",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);


            migrationBuilder.AlterColumn<string>(
                name: "Pattern",
                table: "RegexRolls",
                type: "varchar(3999)",
                maxLength: 3999,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(5000)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "RegexRolls",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OutgoingName",
                table: "Headers",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CircuitId",
                table: "CurrentCircuitBreakerStates",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "BusinessRuleTemplatePropOperators",
                type: "nvarchar(3999)",
                maxLength: 3999,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IncomingName",
                table: "TransformHeader",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3999)",
                oldMaxLength: 3999,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "StaticHeader",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3999)",
                oldMaxLength: 3999,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Pattern",
                table: "RegexRolls",
                type: "varchar(5000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(3999)",
                oldMaxLength: 3999);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "RegexRolls",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3999)",
                oldMaxLength: 3999,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OutgoingName",
                table: "Headers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3999)",
                oldMaxLength: 3999,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CircuitId",
                table: "CurrentCircuitBreakerStates",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3999)",
                oldMaxLength: 3999,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "BusinessRuleTemplatePropOperators",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3999)",
                oldMaxLength: 3999,
                oldNullable: true);
        }
    }
}
