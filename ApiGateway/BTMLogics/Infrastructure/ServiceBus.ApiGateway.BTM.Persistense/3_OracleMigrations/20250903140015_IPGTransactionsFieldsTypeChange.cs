using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class IPGTransactionsFieldsTypeChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {           
            migrationBuilder.AlterColumn<string>(
                name: "TERMID",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NVARCHAR2(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "NUMBER(19)",
                oldNullable: true);                      
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {            
            migrationBuilder.AlterColumn<long>(
                name: "TERMID",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MERCHANTCODE",
                schema: "TRANSACTION",
                table: "IPGTRANSACTIONS",
                type: "NUMBER(19)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(450)",
                oldNullable: true);                      
        }
    }
}
