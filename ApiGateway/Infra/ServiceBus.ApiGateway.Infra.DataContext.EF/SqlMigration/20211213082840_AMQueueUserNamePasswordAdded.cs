using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AMQueueUserNamePasswordAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InPassword",
                table: "AMQueues",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InUserName",
                table: "AMQueues",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OutPassword",
                table: "AMQueues",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OutUserName",
                table: "AMQueues",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InPassword",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "InUserName",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "OutPassword",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "OutUserName",
                table: "AMQueues");
        }
    }
}
