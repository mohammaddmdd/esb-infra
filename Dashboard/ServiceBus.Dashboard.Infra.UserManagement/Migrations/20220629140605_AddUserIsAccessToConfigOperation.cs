using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.Dashboard.Infra.UserManagement.Migrations
{
    public partial class AddUserIsAccessToConfigOperation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAccessToConfigOperation",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccessToConfigOperation",
                table: "AspNetUsers");
        }
    }
}
