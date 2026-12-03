using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvChargingPlanner.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261203214444_CreateReservations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "reservations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                charger_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                duration_hours = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reservations", x => x.id);
                table.ForeignKey(
                    name: "FK_reservations_chargers_charger_id",
                    column: x => x.charger_id,
                    principalTable: "chargers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_reservations_charger_id",
            table: "reservations",
            column: "charger_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "reservations");
    }
}
