using Seatrush.Domain.Events;

namespace Seatrush.Application.Events;

/// <summary>Keeps events. Application says what it needs, Infrastructure decides how.</summary>
public interface IEventStore
{
    Task AddAsync(Event published, CancellationToken cancellationToken);

    /// <returns>The event, or null when there is none with this ID.</returns>
    Task<Event?> FindAsync(Guid id, CancellationToken cancellationToken);
}
