using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class AddAsyncInquiryFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileErrorResponse",
                schema: "Transaction",
                table: "AsyncInquiry",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AsyncInquiryFile",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AsyncInquiryId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsyncInquiryFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsyncInquiryFile_AsyncInquiry_AsyncInquiryId",
                        column: x => x.AsyncInquiryId,
                        principalSchema: "Transaction",
                        principalTable: "AsyncInquiry",
                        principalColumn: "TrackerId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryFile_AsyncInquiryId",
                schema: "Transaction",
                table: "AsyncInquiryFile",
                column: "AsyncInquiryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsyncInquiryFile",
                schema: "Transaction");

            migrationBuilder.DropColumn(
                name: "FileErrorResponse",
                schema: "Transaction",
                table: "AsyncInquiry");
        }
    }
}
