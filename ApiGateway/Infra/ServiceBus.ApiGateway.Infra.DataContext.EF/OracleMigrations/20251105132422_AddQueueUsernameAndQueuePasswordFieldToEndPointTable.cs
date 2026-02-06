using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddQueueUsernameAndQueuePasswordFieldToEndPointTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Queue_Password",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Queue_Username",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "VARCHAR2(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Queue_Password",
                schema: "DBO",
                table: "REQUESTENDPOINTS");

            migrationBuilder.DropColumn(
                name: "Queue_Username",
                schema: "DBO",
                table: "REQUESTENDPOINTS");
        }
    }
}
