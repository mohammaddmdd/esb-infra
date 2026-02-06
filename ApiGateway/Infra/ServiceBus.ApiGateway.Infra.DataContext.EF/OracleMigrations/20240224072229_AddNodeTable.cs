using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleMigrations
{
    /// <inheritdoc />
    public partial class AddNodeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NODES",
                schema: "DBO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IP = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    MACHINENAME = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NODES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AMQUEUENODES",
                schema: "DBO",
                columns: table => new
                {
                    AMQUEUEID = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    NODEID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AMQueueNodes", x => new { x.AMQUEUEID, x.NODEID });
                    table.ForeignKey(
                        name: "FK_AMQUEUENODES_AMQUEUES_AMQUEUEID",
                        column: x => x.AMQUEUEID,
                        principalSchema: "DBO",
                        principalTable: "AMQUEUES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AMQUEUENODES_NODES_NODEID",
                        column: x => x.NODEID,
                        principalSchema: "DBO",
                        principalTable: "NODES",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AMQUEUENODES_NODEID",
                schema: "DBO",
                table: "AMQUEUENODES",
                column: "NODEID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AMQUEUENODES",
                schema: "DBO");

            migrationBuilder.DropTable(
                name: "NODES",
                schema: "DBO");
        }
    }
}
