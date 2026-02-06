using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddBranchFieldToSatnaAndPaya : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Branch",
                schema: "Transaction",
                table: "SatnaTransactions",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Branch",
                schema: "Transaction",
                table: "PayaTransactions",
                maxLength: 20,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Branch",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "Branch",
                schema: "Transaction",
                table: "PayaTransactions");
        }
    }
}
