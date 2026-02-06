using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class DepositWithoutAmountPhoenixTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SUBSYSTEM",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION");

            migrationBuilder.AddColumn<string>(
                name: "DEPOSITTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PORT",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WITHDRAWTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DEPOSITTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION");

            migrationBuilder.DropColumn(
                name: "DUEDATE",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION");

            migrationBuilder.DropColumn(
                name: "PORT",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION");

            migrationBuilder.DropColumn(
                name: "WITHDRAWTRACENUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION");

            migrationBuilder.AddColumn<string>(
                name: "SUBSYSTEM",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
