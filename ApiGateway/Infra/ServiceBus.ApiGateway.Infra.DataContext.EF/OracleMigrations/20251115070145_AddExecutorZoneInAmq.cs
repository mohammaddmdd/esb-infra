using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddExecutorZoneInAmq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EXECUTORZONE",
                schema: "DBO",
                table: "AMQUEUES",
                type: "VARCHAR2(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE ""DBO"".""AMQUEUES"" SET ""EXECUTORZONE""='Dmz' WHERE EXECUTORZONE IS NULL");
		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EXECUTORZONE",
                schema: "DBO",
                table: "AMQUEUES");
        }
    }
}
