using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddRelatedLetterNumberToDepositWithoutAmountPhoenixTransactionsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RELATEDLETTERNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RELATEDLETTERNUMBER",
                schema: "TRANSACTION",
                table: "DEPOSITWITHOUTAMOUNTPHOENIXTRANSACTION");
        }
    }
}
