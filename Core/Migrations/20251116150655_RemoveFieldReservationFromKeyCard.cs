using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFieldReservationFromKeyCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyCards_Reservations_ReservationId",
                table: "KeyCards");

            migrationBuilder.DropIndex(
                name: "IX_KeyCards_ReservationId",
                table: "KeyCards");

            migrationBuilder.DropColumn(
                name: "ReservationId",
                table: "KeyCards");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReservationId",
                table: "KeyCards",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 1,
                column: "ReservationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 2,
                column: "ReservationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 3,
                column: "ReservationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 4,
                column: "ReservationId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_KeyCards_ReservationId",
                table: "KeyCards",
                column: "ReservationId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyCards_Reservations_ReservationId",
                table: "KeyCards",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
