using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class addColumnsToPayFacility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PayFacilityTransaction_BankAccount",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.DropIndex(
                name: "IX_PayFacilityTransaction_FacilityType",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.AlterColumn<string>(
                name: "USERID",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FACILITYTYPE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKACCOUNT",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "COREACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "COREACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COREACCOUNTNUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "COREACCOUNTTYPE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "EFFECTIVEDATE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "FILENUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "LOCATION",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

            migrationBuilder.AlterColumn<string>(
                name: "USERID",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTID",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REFERENCENUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MESSAGE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NCLOB",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FACILITYTYPE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ERRORCODE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINTADDRESS",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONZONE",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BANKACCOUNT",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_BankAccount",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "BANKACCOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_FacilityType",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "FACILITYTYPE");
        }
    }
}
