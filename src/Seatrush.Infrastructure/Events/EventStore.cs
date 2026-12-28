using Microsoft.EntityFrameworkCore;
using Seatrush.Application.Events;
using Seatrush.Domain.Events;
using Seatrush.Infrastructure.Database;

namespace Seatrush.Infrastructure.Events;

/// <summary>Keeps events in PostgreSQL.</summary>
internal sealed class EventStore(SeatrushDbContext database) : IEventStore
{
    public async Task AddAsync(Event published, CancellationToken cancellationToken)
    {
        database.Events.Add(published);
        await database.SaveChangesAsync(cancellationToken);
    }

    // AsNoTracking: we only read, so EF Core doesn't have to watch the event for changes.
    public Task<Event?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        database.Events.AsNoTracking().SingleOrDefaultAsync(row => row.Id == id, cancellationToken);
}
