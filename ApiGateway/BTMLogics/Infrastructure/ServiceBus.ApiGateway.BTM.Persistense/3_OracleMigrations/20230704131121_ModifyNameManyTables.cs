using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._3_OracleMigrations
{
    public partial class ModifyNameManyTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADACTIVATIONTRANSACTION_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION");

            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADCHEQUEISSUETRANSACTION_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION");

            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADCUSTOMERDETAIL_CHAKADACTIVATIONTRANSACTION_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL");

            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADCUSTOMERDETAIL_CHAKADCHEQUEISSUETRANSACTION_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL");

            migrationBuilder.DropForeignKey(
                name: "FK_COMPLETESETTLEMENTTRANSACTION_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION");

            migrationBuilder.DropPrimaryKey(
                name: "PK_COMPLETESETTLEMENTTRANSACTION",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CHAKADCUSTOMERDETAIL",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CHAKADCHEQUEISSUETRANSACTION",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CHAKADACTIVATIONTRANSACTION",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION");

            migrationBuilder.RenameTable(
                name: "COMPLETESETTLEMENTTRANSACTION",
                schema: "TRANSACTION",
                newName: "COMPLETESETTLEMENTTRANSACTIONS",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameTable(
                name: "CHAKADCUSTOMERDETAIL",
                schema: "TRANSACTION",
                newName: "CHAKADCUSTOMERDETAILS",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameTable(
                name: "CHAKADCHEQUEISSUETRANSACTION",
                schema: "TRANSACTION",
                newName: "CHAKADCHEQUEISSUETRANSACTIONS",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameTable(
                name: "CHAKADACTIVATIONTRANSACTION",
                schema: "TRANSACTION",
                newName: "CHAKADACTIVATIONTRANSACTIONS",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameIndex(
                name: "IX_CHAKADCUSTOMERDETAIL_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                newName: "IX_CHAKADCUSTOMERDETAILS_CHEQUEISSUEID");

            migrationBuilder.RenameIndex(
                name: "IX_CHAKADCUSTOMERDETAIL_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                newName: "IX_CHAKADCUSTOMERDETAILS_ACTIVATIONID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_COMPLETESETTLEMENTTRANSACTIONS",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CHAKADCUSTOMERDETAILS",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CHAKADCHEQUEISSUETRANSACTIONS",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CHAKADACTIVATIONTRANSACTIONS",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADACTIVATIONTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADCHEQUEISSUETRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADCUSTOMERDETAILS_CHAKADACTIVATIONTRANSACTIONS_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                column: "ACTIVATIONID",
                principalSchema: "TRANSACTION",
                principalTable: "CHAKADACTIVATIONTRANSACTIONS",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADCUSTOMERDETAILS_CHAKADCHEQUEISSUETRANSACTION_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS",
                column: "CHEQUEISSUEID",
                principalSchema: "TRANSACTION",
                principalTable: "CHAKADCHEQUEISSUETRANSACTIONS",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_COMPLETESETTLEMENTTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADACTIVATIONTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS");

            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADCHEQUEISSUETRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS");

            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADCUSTOMERDETAILS_CHAKADACTIVATIONTRANSACTIONS_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_CHAKADCUSTOMERDETAILS_CHAKADCHEQUEISSUETRANSACTION_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_COMPLETESETTLEMENTTRANSACTIONS_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_COMPLETESETTLEMENTTRANSACTIONS",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTIONS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CHAKADCUSTOMERDETAILS",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAILS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CHAKADCHEQUEISSUETRANSACTIONS",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTIONS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CHAKADACTIVATIONTRANSACTIONS",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTIONS");

            migrationBuilder.RenameTable(
                name: "COMPLETESETTLEMENTTRANSACTIONS",
                schema: "TRANSACTION",
                newName: "COMPLETESETTLEMENTTRANSACTION",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameTable(
                name: "CHAKADCUSTOMERDETAILS",
                schema: "TRANSACTION",
                newName: "CHAKADCUSTOMERDETAIL",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameTable(
                name: "CHAKADCHEQUEISSUETRANSACTIONS",
                schema: "TRANSACTION",
                newName: "CHAKADCHEQUEISSUETRANSACTION",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameTable(
                name: "CHAKADACTIVATIONTRANSACTIONS",
                schema: "TRANSACTION",
                newName: "CHAKADACTIVATIONTRANSACTION",
                newSchema: "TRANSACTION");

            migrationBuilder.RenameIndex(
                name: "IX_CHAKADCUSTOMERDETAILS_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                newName: "IX_CHAKADCUSTOMERDETAIL_CHEQUEISSUEID");

            migrationBuilder.RenameIndex(
                name: "IX_CHAKADCUSTOMERDETAILS_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                newName: "IX_CHAKADCUSTOMERDETAIL_ACTIVATIONID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_COMPLETESETTLEMENTTRANSACTION",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CHAKADCUSTOMERDETAIL",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CHAKADCHEQUEISSUETRANSACTION",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CHAKADACTIVATIONTRANSACTION",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADACTIVATIONTRANSACTION_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADACTIVATIONTRANSACTION",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADCHEQUEISSUETRANSACTION_TRANSACTION_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "CHAKADCHEQUEISSUETRANSACTION",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADCUSTOMERDETAIL_CHAKADACTIVATIONTRANSACTION_ACTIVATIONID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "ACTIVATIONID",
                principalSchema: "TRANSACTION",
                principalTable: "CHAKADACTIVATIONTRANSACTION",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHAKADCUSTOMERDETAIL_CHAKADCHEQUEISSUETRANSACTION_CHEQUEISSUEID",
                schema: "TRANSACTION",
                table: "CHAKADCUSTOMERDETAIL",
                column: "CHEQUEISSUEID",
                principalSchema: "TRANSACTION",
                principalTable: "CHAKADCHEQUEISSUETRANSACTION",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_COMPLETESETTLEMENTTRANSACTION_TRANSACTIONS_TRANSACTIONID",
                schema: "TRANSACTION",
                table: "COMPLETESETTLEMENTTRANSACTION",
                column: "TRANSACTIONID",
                principalSchema: "TRANSACTION",
                principalTable: "TRANSACTIONS",
                principalColumn: "TRANSACTIONID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
