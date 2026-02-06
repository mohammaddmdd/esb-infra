using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddAsyncInquiryFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "UPDATEDATE",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_DETAIL",
                type: "TIMESTAMP",
                maxLength: 6,
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)");

            migrationBuilder.AddColumn<string>(
                name: "FILEERRORRESPONSE",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                type: "NCLOB",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ASYNC_INQUIRY_FILE",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PATH = table.Column<string>(type: "NCLOB", nullable: true),
                    STATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UPDATEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    ASYNCINQUIRYID = table.Column<string>(type: "NVARCHAR2(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASYNC_INQUIRY_FILE", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ASYNC_INQUIRY_FILE_ASYNC_INQUIRY_ASYNCINQUIRYID",
                        column: x => x.ASYNCINQUIRYID,
                        principalSchema: "TRANSACTION",
                        principalTable: "ASYNC_INQUIRY",
                        principalColumn: "TRACKERID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ASYNC_INQUIRY_FILE_ASYNCINQUIRYID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_FILE",
                column: "ASYNCINQUIRYID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ASYNC_INQUIRY_FILE",
                schema: "TRANSACTION");

            migrationBuilder.DropColumn(
                name: "FILEERRORRESPONSE",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY");

            migrationBuilder.AlterColumn<decimal>(
                name: "AMOUNT",
                schema: "TRANSACTION",
                table: "IPGINSTALLMENTPAYMENTDETAILS",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UPDATEDATE",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_DETAIL",
                type: "TIMESTAMP(7)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP",
                oldMaxLength: 6);
        }
    }
}
