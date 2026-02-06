using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class changeCashingChequeMetaData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "METADATA",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                type: "NCLOB",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR2(4000)",
                oldMaxLength: 4000,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "METADATA",
                schema: "TRANSACTION",
                table: "CASHINGCHEQUETRANSACTIONS",
                type: "VARCHAR2(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NCLOB",
                oldNullable: true);
        }
    }
}
