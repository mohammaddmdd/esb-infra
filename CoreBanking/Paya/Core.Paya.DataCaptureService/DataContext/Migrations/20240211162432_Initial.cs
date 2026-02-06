using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Paya.DataCaptureService.DataContext.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "DBO");

            migrationBuilder.CreateTable(
                name: "DATACAPTURETESTS",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    FILENAME = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATACAPTURETESTS", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DATACAPTURETESTS",
                schema: "DBO");
        }
    }
}
