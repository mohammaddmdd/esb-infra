using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Migrations
{
    public partial class AddShaparakReferenseNumberToPayaTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShaparakReferenceNumber",
                schema: "Transaction",
                table: "PayaTransactions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShaparakReferenceNumber",
                schema: "Transaction",
                table: "PayaTransactions");
        }
    }
}
