using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddIssueDocumentTransactionTypeToPodIssueDocumentTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ISSUEDOCUMENTTRANSACTIONTYPE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION",
                type: "NUMBER(10)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISSUEDOCUMENTTRANSACTIONTYPE",
                schema: "TRANSACTION",
                table: "PODISSUEDOCUMENTTRANSACTION");
        }
    }
}
