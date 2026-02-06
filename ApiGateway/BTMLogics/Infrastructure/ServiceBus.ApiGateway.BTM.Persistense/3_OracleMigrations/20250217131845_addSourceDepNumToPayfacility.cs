using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class addSourceDepNumToPayfacility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);

           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SOURCEDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS");

        }
    }
}
