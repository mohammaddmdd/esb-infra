using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddNewFieldToRequestEndPointTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "CERTIFICATE",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "BLOB",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CERTIFICATEPASSWORD",
                schema: "DBO",
                table: "REQUESTENDPOINTS",
                type: "NVARCHAR2(2000)",
                maxLength: 2000,
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "CERTIFICATE",
                schema: "DBO",
                table: "REQUESTENDPOINTS");

            migrationBuilder.DropColumn(
                name: "CERTIFICATEPASSWORD",
                schema: "DBO",
                table: "REQUESTENDPOINTS");

        }
    }
}
