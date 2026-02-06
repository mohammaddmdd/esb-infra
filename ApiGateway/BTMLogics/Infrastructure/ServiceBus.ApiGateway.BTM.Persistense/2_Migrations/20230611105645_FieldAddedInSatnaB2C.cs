using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class FieldAddedInSatnaB2C : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAutoVerify",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDirectVerify",
                schema: "Transaction",
                table: "SatnaB2CTransactions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAutoVerify",
                schema: "Transaction",
                table: "SatnaB2CTransactions");

            migrationBuilder.DropColumn(
                name: "IsDirectVerify",
                schema: "Transaction",
                table: "SatnaB2CTransactions");
        }
    }
}
