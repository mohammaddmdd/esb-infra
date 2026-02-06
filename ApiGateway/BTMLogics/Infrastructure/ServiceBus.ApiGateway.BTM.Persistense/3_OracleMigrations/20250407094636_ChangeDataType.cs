using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class ChangeDataType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYATRANSACTIONID",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                type: "VARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PAYATRANSACTIONID",
                schema: "TRANSACTION",
                table: "OPENINGLONGTERMDEPOSITTRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(450)",
                oldMaxLength: 450,
                oldNullable: true);
        }
    }
}
