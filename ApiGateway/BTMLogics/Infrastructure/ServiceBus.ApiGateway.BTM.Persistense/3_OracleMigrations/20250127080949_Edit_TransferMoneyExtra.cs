using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class Edit_TransferMoneyExtra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SOURCEIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTNATIONALCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVERFULLNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100 CHAR)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SOURCEIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "REQUESTNATIONALCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RECEIVERFULLNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(100 CHAR)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LASTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FIRSTNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHNAME",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DOCUMENTITEMRELATEBRANCHCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DESTINATIONIBAN",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYEXTRAINFOTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(250)",
                oldMaxLength: 250,
                oldNullable: true);
        }
    }
}