using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class ReceivePodInstallmentTransactionsMetaDataAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetaData",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetaData",
                schema: "Transaction",
                table: "ReceivePodInstallmentTransactions");
        }
    }
}
