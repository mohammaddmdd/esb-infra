using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class GroupPaymentTransactionChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CALLBACKURL",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "DATETIME",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ERRORFILESIZE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "STATE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "TOTALAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "TOTALCOMMISSIONACHAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "TOTALCOMMISSIONSATNAAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.RenameColumn(
                name: "ISVALIDCHECKSUM",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                newName: "ISAUTOVERIFY");

            migrationBuilder.RenameColumn(
                name: "FILESIZE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                newName: "THRESHOLDAMOUNT");

            migrationBuilder.RenameColumn(
                name: "ERRORFILEPATH",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                newName: "RECORDERRORSLIST");

            migrationBuilder.AddColumn<bool>(
                name: "ISAUTOVERIFY",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ISDIRECTVERIFY",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "CHECKSUM",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AUTOCONTINUE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ERRORCOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FILENAME",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JOBSTATE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RETRYCOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISAUTOVERIFY",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ISDIRECTVERIFY",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "AUTOCONTINUE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ERRORCOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "FILENAME",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "JOBSTATE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "RETRYCOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");

            migrationBuilder.RenameColumn(
                name: "THRESHOLDAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                newName: "FILESIZE");

            migrationBuilder.RenameColumn(
                name: "RECORDERRORSLIST",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                newName: "ERRORFILEPATH");

            migrationBuilder.RenameColumn(
                name: "ISAUTOVERIFY",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                newName: "ISVALIDCHECKSUM");

            migrationBuilder.AlterColumn<string>(
                name: "CHECKSUM",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NCLOB",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CALLBACKURL",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DATETIME",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DESCRIPTION",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NCLOB",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ERRORFILESIZE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(19)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "STATE",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TOTALAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TOTALCOMMISSIONACHAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TOTALCOMMISSIONSATNAAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(18,2)",
                nullable: true);
        }
    }
}
