using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class AddAsyncInquiry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ASYNC_INQUIRY",
                schema: "TRANSACTION",
                columns: table => new
                {
                    TRACKERID = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false),
                    STATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    REGISTRATIONDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    COMPLETEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    CALLBACKURL = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    REQUESTID = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    CLIENTID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    EXECUTORZONE = table.Column<string>(type: "NVARCHAR2(25)", nullable: true),
                    MODULEAPIID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MAXTRYTIME = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RETRYABLERSCODES = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    ASYNCQADDRESS = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    QUEUEREQUEST = table.Column<string>(type: "NCLOB", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASYNC_INQUIRY", x => x.TRACKERID);
                });

            migrationBuilder.CreateTable(
                name: "ASYNC_INQUIRY_DETAIL",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    REFID = table.Column<int>(type: "NUMBER(10)", maxLength: 500, nullable: false),
                    REQUESTBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RESPONSEDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: true),
                    RESPONSEBODY = table.Column<string>(type: "NCLOB", nullable: true),
                    RSCODE = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ISCOMPLETED = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    RETRYCOUNT = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    LASTTRYTIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATEDATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    ASYNCINQUIRYID = table.Column<string>(type: "NVARCHAR2(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASYNC_INQUIRY_DETAIL", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ASYNC_INQUIRY_DETAIL_ASYNC_INQUIRY_ASYNCINQUIRYID",
                        column: x => x.ASYNCINQUIRYID,
                        principalSchema: "TRANSACTION",
                        principalTable: "ASYNC_INQUIRY",
                        principalColumn: "TRACKERID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_ClientId",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                column: "CLIENTID");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_CompleteDate",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                column: "COMPLETEDATE");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_ModuleApiId",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                column: "MODULEAPIID");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_RegistrationDate",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                column: "REGISTRATIONDATE");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_RequestId",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                column: "REQUESTID");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequest_TrackerId",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY",
                column: "TRACKERID");

            migrationBuilder.CreateIndex(
                name: "IX_ASYNC_INQUIRY_DETAIL_ASYNCINQUIRYID",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_DETAIL",
                column: "ASYNCINQUIRYID");

            migrationBuilder.CreateIndex(
                name: "IX_AsyncInquiryRequestDetail_RefId",
                schema: "TRANSACTION",
                table: "ASYNC_INQUIRY_DETAIL",
                column: "REFID");

            migrationBuilder.Sql("CREATE SEQUENCE  \"TRANSACTION\".\"ASYNC_INQUIRY_DETAIL_SEQ\"  MINVALUE 1 MAXVALUE 9999999999999999999999999999 INCREMENT BY 1 START WITH 10000020 CACHE 20 NOORDER  NOCYCLE  NOKEEP  NOSCALE  GLOBAL ;");
            migrationBuilder.Sql(@"
create or replace trigger TRANSACTION.ASYNC_INQUIRY_DETAIL_id_trg
before insert on TRANSACTION.ASYNC_INQUIRY_DETAIL
for each row
begin
    select to_char(TRANSACTION.ASYNC_INQUIRY_DETAIL_SEQ.nextval) into :new.Id from dual;
end;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("drop trigger TRANSACTION.ASYNC_INQUIRY_DETAIL_id_trg");
            migrationBuilder.Sql("drop SEQUENCE TRANSACTION.ASYNC_INQUIRY_DETAIL_SEQ");

            migrationBuilder.DropTable(
                name: "ASYNC_INQUIRY_DETAIL",
                schema: "TRANSACTION");

            migrationBuilder.DropTable(
                name: "ASYNC_INQUIRY",
                schema: "TRANSACTION");
        }
    }
}
