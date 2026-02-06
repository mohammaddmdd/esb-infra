using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class GroupPaymentColumnAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Billnumber",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Transaction",
                table: "GroupPaymentTransactions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Billnumber",
                schema: "Transaction",
                table: "GroupPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Transaction",
                table: "GroupPaymentTransactions");
        }
    }
}
