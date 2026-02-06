using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AddCacheIdInModuleApi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Script not Remove
            //ALTER TABLE [RequestCaches] ADD DEFAULT NEWSEQUENTIALID() FOR Id

            migrationBuilder.AddColumn<string>(
                name: "CacheId",
                table: "ModuleApis",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CacheId",
                table: "ModuleApis");
        }
    }
}
