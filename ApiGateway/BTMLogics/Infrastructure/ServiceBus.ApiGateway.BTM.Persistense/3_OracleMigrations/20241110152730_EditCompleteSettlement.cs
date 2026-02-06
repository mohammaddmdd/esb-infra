using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class EditCompleteSettlement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SETTLEMENTTYPE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_SettlementType",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                column: "SETTLEMENTTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompleteSettlementTransaction_SettlementType",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "SETTLEMENTTYPE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS");
        }
    }
}
