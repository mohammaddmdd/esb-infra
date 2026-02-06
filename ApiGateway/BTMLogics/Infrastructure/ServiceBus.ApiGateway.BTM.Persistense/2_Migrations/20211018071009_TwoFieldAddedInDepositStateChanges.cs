using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class TwoFieldAddedInDepositStateChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "BlockedAmount",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<decimal>(
                name: "BlockAmount",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "BlockOrUnBlockLetterId",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BlockTypes",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LetterCause",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlockOrUnBlockLetterId",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "BlockTypes",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.DropColumn(
                name: "LetterCause",
                schema: "Transaction",
                table: "DepositStateChangesTransaction");

            migrationBuilder.AlterColumn<long>(
                name: "BlockedAmount",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<long>(
                name: "BlockAmount",
                schema: "Transaction",
                table: "DepositStateChangesTransaction",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
