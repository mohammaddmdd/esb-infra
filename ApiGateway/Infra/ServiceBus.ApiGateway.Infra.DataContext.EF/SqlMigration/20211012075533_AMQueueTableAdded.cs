using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class AMQueueTableAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AMQueues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InBondQueueName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OutBondQueueName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CorrellationName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InEndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    OutEndPointAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ConcurrentConsumerCount = table.Column<int>(type: "int", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AMQueues", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AMQueues");
        }
    }
}
