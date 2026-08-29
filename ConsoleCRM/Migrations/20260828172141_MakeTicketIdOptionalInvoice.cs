using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleCRM.Migrations
{
    /// <inheritdoc />
    public partial class MakeTicketIdOptionalInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Tickets_TicketId",
                table: "Invoices");

            migrationBuilder.AlterColumn<int>(
                name: "TicketId",
                table: "Invoices",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Tickets_TicketId",
                table: "Invoices",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Tickets_TicketId",
                table: "Invoices");

            migrationBuilder.AlterColumn<int>(
                name: "TicketId",
                table: "Invoices",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Tickets_TicketId",
                table: "Invoices",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
