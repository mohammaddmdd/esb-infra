using Microsoft.EntityFrameworkCore.Migrations;

namespace Simulator.DbLayer.Migrations
{
    public partial class AddPostmanToScenario : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Postman",
                schema: "Simulator",
                table: "Scenario",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Postman",
                schema: "Simulator",
                table: "Scenario");
        }
    }
}
