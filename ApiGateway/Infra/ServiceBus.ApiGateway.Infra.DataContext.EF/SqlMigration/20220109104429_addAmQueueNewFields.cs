using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.SqlMigration
{
    public partial class addAmQueueNewFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedDate",
                table: "AMQueues",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "AcknowledgementMode",
                table: "AMQueues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AcknowledgementStrategy",
                table: "AMQueues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxIncomingRequestCheckingInterval",
                table: "AMQueues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxIncomingRequestCount",
                table: "AMQueues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MsgDeliveryMode",
                table: "AMQueues",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcknowledgementMode",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "AcknowledgementStrategy",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "MaxIncomingRequestCheckingInterval",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "MaxIncomingRequestCount",
                table: "AMQueues");

            migrationBuilder.DropColumn(
                name: "MsgDeliveryMode",
                table: "AMQueues");

            migrationBuilder.DropColumn(
               name: "LastModifiedDate",
               table: "AMQueues");
        }
    }
}
