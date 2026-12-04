using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvChargingPlanner.Api.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    internal const string NoOverlappingReservationsConstraint = "reservations_no_overlapping_charger";

    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");
        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.ChargerId).HasColumnName("charger_id");
        builder.Property(r => r.UserId).HasColumnName("user_id");
        builder.Property(r => r.StartsAt).HasColumnName("starts_at");
        builder.Property(r => r.DurationHours).HasColumnName("duration_hours");
        builder.Property(r => r.CancelledAt).HasColumnName("cancelled_at");
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Charger)
            .WithMany()
            .HasForeignKey(r => r.ChargerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
