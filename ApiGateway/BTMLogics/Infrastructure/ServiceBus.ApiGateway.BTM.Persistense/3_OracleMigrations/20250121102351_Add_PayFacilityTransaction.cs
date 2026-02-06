using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class Add_PayFacilityTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PAYFACILITYTRANSACTIONS",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    USERID = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "NUMBER(18,2)", nullable: true),
                    FACILITYTYPE = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    BANKACCOUNT = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    REFERENCENUMBER = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    ERRORCODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    INSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: true),
                    ISSUCCESS = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    TRANSACTIONTYPE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REQUESTZONE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    DESTINATIONZONE = table.Column<string>(type: "NVARCHAR2(25)", maxLength: 25, nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MESSAGE = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    CREATEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    BASEDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    ENDPOINTADDRESS = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: true),
                    FLOWINDEX = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PAYFACILITYTRANSACTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PAYFACILITYTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                        column: x => x.TRANSACTIONID,
                        principalSchema: "TRANSACTION",
                        principalTable: "TRANSACTIONS",
                        principalColumn: "TRANSACTIONID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_BankAccount",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "BANKACCOUNT");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_BaseDateTime",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "BASEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_CreateDateTime",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "CREATEDATETIME");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_FacilityType",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "FACILITYTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_InsertDate",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "INSERTDATE");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_IsSuccess",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "ISSUCCESS");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_RequestId",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_RsCode",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "RSCODE");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_TransactionId",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "TRANSACTIONID");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_TransactionType",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "TRANSACTIONTYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PayFacilityTransaction_UserId",
                schema: "TRANSACTION",
                table: "PAYFACILITYTRANSACTIONS",
                column: "USERID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PAYFACILITYTRANSACTIONS",
                schema: "TRANSACTION");
        }
    }
}