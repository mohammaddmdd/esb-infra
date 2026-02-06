using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations
{
    public partial class AddAnotherIdColumnToBtmExceptionPoolTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.RenameColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "BTMExceptionPools",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
               name: "RequestId",
               schema: "Transaction",
               table: "BTMExceptionPools",
               type: "nvarchar(500)",
               maxLength: 500,
               nullable: false,
               defaultValue: "");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "Transaction",
                table: "BTMExceptionPools");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "Transaction",
                table: "BTMExceptionPools",
                newName: "RequestId");
        }
    }
}
