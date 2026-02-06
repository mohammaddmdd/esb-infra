using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class EditBlockCreditTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                type: "NUMBER(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "NUMBER(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "BLOCKTYPE",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                type: "VARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BlockCreditTransaction_BlockType",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                column: "BLOCKTYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BlockCreditTransaction_BlockType",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "BLOCKTYPE",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "BLOCKCREDITTRANSACTIONS",
                type: "NUMBER(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "NUMBER(18,2)",
                oldNullable: true);
        }
    }
}
