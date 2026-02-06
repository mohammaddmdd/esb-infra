using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddTrackingCodeToDepositChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TrackingCode",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepositStateChangesTransaction_TrackingCode",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                column: "TrackingCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DepositStateChangesTransaction_TrackingCode",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "TrackingCode",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");
        }
    }
}
