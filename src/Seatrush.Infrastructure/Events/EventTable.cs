using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seatrush.Domain.Events;

namespace Seatrush.Infrastructure.Events;

/// <summary>How an event is written down in PostgreSQL. Domain doesn't know about this.</summary>
internal sealed class EventTable : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> table)
    {
        table.ToTable("events");
        table.HasKey(row => row.Id);

        // We make the ID ourselves, so the database doesn't have to.
        table.Property(row => row.Id).HasColumnName("id").ValueGeneratedNever();
        table.Property(row => row.Title).HasColumnName("title").HasMaxLength(Event.TitleLimit);
        table.Property(row => row.Description).HasColumnName("description").HasMaxLength(Event.DescriptionLimit);
        // As a word, not a number: reordering the list in the code can't change old events.
        table.Property(row => row.Category).HasColumnName("category").HasConversion<string>().HasMaxLength(20);
        table.Property(row => row.City).HasColumnName("city").HasMaxLength(Event.CityLimit);
        table.Property(row => row.Venue).HasColumnName("venue").HasMaxLength(Event.VenueLimit);
        table.Property(row => row.StartsAt).HasColumnName("starts_at");
    }
}
