using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIsNewSatnaColoumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ISNEWSATNA",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ISNEWSATNA",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ISNEWSATNA",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISNEWSATNA",
                schema: "TRANSACTION",
                table: "SATNATRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ISNEWSATNA",
                schema: "TRANSACTION",
                table: "SATNAB2CTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ISNEWSATNA",
                schema: "TRANSACTION",
                table: "SATNAB2BTRANSACTIONS");
        }
    }
}
