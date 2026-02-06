using Microsoft.EntityFrameworkCore.Migrations;

namespace TransactionService.Migrations
{
    public partial class TransferResultRemovedFromReverseJobInfos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransferResult",
                schema: "Transaction",
                table: "ReverseJobInfos");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "TransferResult",
                schema: "Transaction",
                table: "ReverseJobInfos",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);
        }
    }
}
