using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class Update_CashInCheque_CashType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CASHTYPE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashInCheque_CashType",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS",
                column: "CASHTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CashInCheque_CashType",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "CASHTYPE",
                schema: "TRANSACTION",
                table: "CASHINCHEQUETRANSACTIONS");
        }
    }
}
