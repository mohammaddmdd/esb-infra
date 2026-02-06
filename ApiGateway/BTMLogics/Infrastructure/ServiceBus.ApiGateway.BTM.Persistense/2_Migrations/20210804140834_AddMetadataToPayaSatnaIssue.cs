using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddMetadataToPayaSatnaIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetaData",
                schema: "Transaction",
                table: "SatnaTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaData",
                schema: "Transaction",
                table: "PayaTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaData",
                schema: "Transaction",
                table: "IssueTransaction",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetaData",
                schema: "Transaction",
                table: "SatnaTransactions");

            migrationBuilder.DropColumn(
                name: "MetaData",
                schema: "Transaction",
                table: "PayaTransactions");

            migrationBuilder.DropColumn(
                name: "MetaData",
                schema: "Transaction",
                table: "IssueTransaction");
        }
    }
}
