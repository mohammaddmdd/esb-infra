using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    /// <inheritdoc />
    public partial class RedisContradiction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionTrackers",
                schema: "Transaction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RequesterNodeKey = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SenderNodeCreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdaterNodeKey = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UpdaterStartedNodeTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    AppInsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DbInsertDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionTrackers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionTracker_TransactionId",
                schema: "Transaction",
                table: "TransactionTrackers",
                column: "TransactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionTrackers",
                schema: "Transaction");
        }
    }
}
