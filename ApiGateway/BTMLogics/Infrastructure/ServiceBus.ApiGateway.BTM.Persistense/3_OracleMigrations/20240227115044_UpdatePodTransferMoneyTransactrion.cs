using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class UpdatePodTransferMoneyTransactrion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EXTRAINFO",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SRCDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SRCTOOLCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SRCTOOLID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TOOLCODETYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PodTransferMoneyTransactrion_ToolCodeType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS",
                column: "TOOLCODETYPE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PodTransferMoneyTransactrion_ToolCodeType",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "DETAILTYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "EXTRAINFO",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "PAYMENTID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "SRCDEPOSITNUMBER",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "SRCTOOLCODE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "SRCTOOLID",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");

            migrationBuilder.DropColumn(
                name: "TOOLCODETYPE",
                schema: "TRANSACTION",
                table: "PODTRANSFERMONEYTRANSACTRIONS");
        }
    }
}
