using Microsoft.EntityFrameworkCore;
using Seatrush.Domain.Events;

namespace Seatrush.Infrastructure.Database;

/// <summary>EF Core's view of our database: which tables there are, and what a row becomes.</summary>
internal sealed class SeatrushDbContext(DbContextOptions<SeatrushDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();

    /// <summary>Collects every table description in this project, like EventTable.</summary>
    protected override void OnModelCreating(ModelBuilder model) =>
        model.ApplyConfigurationsFromAssembly(typeof(SeatrushDbContext).Assembly);
}
