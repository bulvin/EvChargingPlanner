using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvChargingPlanner.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261204205414_AddReservationCancellation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "cancelled_at",
            table: "reservations",
            type: "timestamp with time zone",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "cancelled_at",
            table: "reservations");
    }
}
