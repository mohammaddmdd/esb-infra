using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class FixZoneAndTableColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Zone",
                table: "ModuleApiSteps",
                type: "varchar(100)",
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Zone",
                table: "ModuleApis",
                type: "varchar(100)",
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Zone",
                table: "Mediators",
                type: "varchar(100)",
                nullable: false,
                defaultValue: "Dmz",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "ExecutorZones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QueueName = table.Column<string>(type: "varchar(50)", nullable: false),
                    IsProxyZone = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.ExecutorZones", x => x.Id);
                });

            migrationBuilder.Sql(@"insert into [dbo].[ExecutorZones](QueueName,IsProxyZone) values
('Dmz',1),
('Mz',1)
");

//            migrationBuilder.Sql(@"update [dbo].[RequestLogs] set 
//EsbRequestZone=(case when EsbRequestZone like N'%d%' or EsbRequestZone is null then 'Dmz' else 'Mz' end)");

            migrationBuilder.Sql(@"update [dbo].[ModuleApiSteps] set 
Zone=(case when Zone=0 or Zone is null then 'Dmz' else 'Mz' end)");

            migrationBuilder.Sql(@"update [dbo].[ModuleApis] set 
Zone=(case when Zone=0 or Zone is null then 'Dmz' else 'Mz' end)");

            migrationBuilder.Sql(@"update [dbo].[Mediators] set 
Zone=(case when Zone=0 or Zone is null then 'Dmz' else 'Mz' end)");

            migrationBuilder.CreateIndex(
                name: "IX_ExecutorZones_QueueName",
                table: "ExecutorZones",
                column: "QueueName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExecutorZones");

            migrationBuilder.Sql(@"update [dbo].[ModuleApiSteps] set 
Zone=(case when LOWER(Zone) like N'%d%' or Zone is null then 0 else 1 end)");

            migrationBuilder.Sql(@"update [dbo].[ModuleApis] set 
Zone=(case when LOWER(Zone) like N'%d%' or Zone is null then 0 else 1 end)");

            migrationBuilder.Sql(@"update [dbo].[Mediators] set 
Zone=(case when LOWER(Zone) like N'%d%' or Zone is null then 0 else 1 end)");

            migrationBuilder.AlterColumn<int>(
                name: "Zone",
                table: "ModuleApiSteps",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Zone",
                table: "ModuleApis",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Zone",
                table: "Mediators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldNullable: true);
        }
    }
}
