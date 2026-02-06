using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddPersonnelCodeAndUserNameToPayaTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PERSONNELCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "USERNAME",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "VARCHAR2(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PERSONNELCODE",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "USERNAME",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS");
        }
    }
}
