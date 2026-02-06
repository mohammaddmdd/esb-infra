using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class UpdatePodTransferMoneyTransactrion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DetailType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtraInfo",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SrcDepositNumber",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SrcToolCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SrcToolId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ToolCodeType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_ToolCodeType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions",
                column: "ToolCodeType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PodTransferMoneyTransactrion_ToolCodeType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "DetailType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ExtraInfo",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "SrcDepositNumber",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "SrcToolCode",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "SrcToolId",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");

            migrationBuilder.DropColumn(
                name: "ToolCodeType",
                schema: "Transaction",
                table: "PodTransferMoneyTransactrions");
        }
    }
}
