using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class AddReturnOnlyCommissionAmountToCommissionTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RETURNONLYCOMMISSIONAMOUNT",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RETURNONLYCOMMISSIONAMOUNT",
                schema: "TRANSACTION",
                table: "COMMISSIONTRANSACTIONS");
        }
    }
}
