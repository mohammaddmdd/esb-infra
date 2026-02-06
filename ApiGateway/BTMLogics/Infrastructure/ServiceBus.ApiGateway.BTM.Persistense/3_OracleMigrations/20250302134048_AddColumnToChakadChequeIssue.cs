using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddColumnToChakadChequeIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {           
            migrationBuilder.AddColumn<string>(
                name: "USERREQUESTID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "USERREQUESTID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS");                                    
        }
    }
}
