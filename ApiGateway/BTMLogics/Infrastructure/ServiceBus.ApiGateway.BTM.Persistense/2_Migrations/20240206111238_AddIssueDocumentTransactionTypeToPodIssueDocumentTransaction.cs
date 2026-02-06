using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddIssueDocumentTransactionTypeToPodIssueDocumentTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IssueDocumentTransactionType",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IssueDocumentTransactionType",
                schema: "Transaction",
                table: "PodIssueDocumentTransaction");
        }
    }
}
