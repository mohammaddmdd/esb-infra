using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class AddTotalAmountInGrooupPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TOTALAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS",
                type: "NUMBER(19)",
                nullable: false,
                defaultValue: 0L);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TOTALAMOUNT",
                schema: "TRANSACTION",
                table: "GROUPPAYMENTTRANSACTIONS");
        }
    }
}
