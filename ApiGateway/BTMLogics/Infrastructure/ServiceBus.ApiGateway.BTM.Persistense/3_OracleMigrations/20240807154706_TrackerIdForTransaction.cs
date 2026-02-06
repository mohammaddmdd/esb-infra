using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class TrackerIdForTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_TrackerId",
                schema: "TRANSACTION",
                table: "TRANSACTIONS",
                column: "TRACKERID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transaction_TrackerId",
                schema: "TRANSACTION",
                table: "TRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "TRACKERID",
                schema: "TRANSACTION",
                table: "TRANSACTIONS");
        }
    }
}
