using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddPropertyToPaya : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ISNEWPAYA",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS",
                type: "NUMBER(1)",
                nullable: true);    
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISNEWPAYA",
                schema: "TRANSACTION",
                table: "PAYATRANSACTIONS");      
        }
    }
}
