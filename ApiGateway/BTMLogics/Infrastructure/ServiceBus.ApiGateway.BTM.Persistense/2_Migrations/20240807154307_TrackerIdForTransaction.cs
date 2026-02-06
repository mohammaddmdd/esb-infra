using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class TrackerIdForTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrackerId",
                schema: "Transaction",
                table: "Transactions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_TrackerId",
                schema: "Transaction",
                table: "Transactions",
                column: "TrackerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transaction_TrackerId",
                schema: "Transaction",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TrackerId",
                schema: "Transaction",
                table: "Transactions");
        }
    }
}
