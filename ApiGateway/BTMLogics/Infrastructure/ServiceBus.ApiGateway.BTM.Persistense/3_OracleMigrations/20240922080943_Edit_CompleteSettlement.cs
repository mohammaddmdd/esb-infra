using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class Edit_CompleteSettlement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompleteSettlementTransaction_BranchCode",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                column: "BRANCHCODE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompleteSettlementTransaction_BranchCode",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "BRANCHCODE",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS");
        }
    }
}
