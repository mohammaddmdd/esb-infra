using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    /// <inheritdoc />
    public partial class RedisContradiction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TRANSACTION_TRACKER",
                schema: "TRANSACTION",
                columns: table => new
                {
                    ID = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    TRANSACTIONID = table.Column<string>(type: "VARCHAR2(450)", maxLength: 450, nullable: false),
                    REQUESTERNODEKEY = table.Column<string>(type: "VARCHAR2(150)", maxLength: 150, nullable: false),
                    SENDERNODECREATIONDATETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    UPDATERNODEKEY = table.Column<string>(type: "VARCHAR2(150)", maxLength: 150, nullable: false),
                    UPDATERSTARTEDNODETIME = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    STATE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    APPINSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false),
                    DBINSERTDATE = table.Column<DateTime>(type: "TIMESTAMP", maxLength: 6, nullable: false, defaultValueSql: "SYSTIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSACTION_TRACKER", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionTracker_TransactionId",
                schema: "TRANSACTION",
                table: "TRANSACTION_TRACKER",
                column: "TRANSACTIONID");


            migrationBuilder.Sql("CREATE SEQUENCE  \"TRANSACTION\".\"SEQ_TRANSACTION_TRACKER\"  MINVALUE 1 MAXVALUE 9999999999999999999999999999 INCREMENT BY 1 START WITH 1 CACHE 100000 NOORDER  NOCYCLE;");
            migrationBuilder.Sql(@"
                                 create or replace trigger TRANSACTION.TRANSACTION_TRACKER_id_trg
                                 before insert on TRANSACTION.TRANSACTION_TRACKER
                                 for each row
                                 begin
                                     select to_char(TRANSACTION.SEQ_TRANSACTION_TRACKER.nextval) into :new.Id from dual;
                                 end;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TRANSACTION_TRACKER",
                schema: "TRANSACTION");

            migrationBuilder.Sql("drop trigger  TRANSACTION.TRANSACTION_TRACKER_id_trg");
            migrationBuilder.Sql("drop SEQUENCE TRANSACTION.SEQ_TRANSACTION_TRACKER");
        }
    }
}
