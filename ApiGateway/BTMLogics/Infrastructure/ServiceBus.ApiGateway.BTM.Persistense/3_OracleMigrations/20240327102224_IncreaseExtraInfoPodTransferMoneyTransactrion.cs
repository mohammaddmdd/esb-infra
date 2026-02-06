using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class IncreaseExtraInfoPodTransferMoneyTransactrion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EXTRAINFO",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NCLOB",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EXTRAINFO",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");
        }
    }
}
