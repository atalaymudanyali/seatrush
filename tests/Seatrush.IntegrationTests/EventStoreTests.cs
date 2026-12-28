using Microsoft.Extensions.DependencyInjection;
using Seatrush.Application.Events;
using Seatrush.Domain.Events;

namespace Seatrush.IntegrationTests;

public class EventStoreTests(ApiWithDatabase api) : IClassFixture<ApiWithDatabase>
{
    [Fact]
    public async Task An_unknown_ID_finds_nothing() =>
        Assert.Null(await Find(Guid.NewGuid()));

    [Fact]
    public async Task A_saved_event_can_be_read_back()
    {
        var saved = JazzNight();
        await Save(saved);
        var found = await Find(saved.Id);
        Assert.Equivalent(saved, found);
    }

    /// <summary>A valid event, not saved yet.</summary>
    private static Event JazzNight() =>
        Event.Publish(
            "Jazz Night", "Two hours of live jazz.", "concert", "Izmir", "Harbour Hall",
            startsAt: new DateTimeOffset(2027, 2, 1, 20, 0, 0, TimeSpan.FromHours(3)),
            now: new DateTimeOffset(2027, 1, 10, 12, 0, 0, TimeSpan.Zero));

    private async Task Save(Event published)
    {
        await using var scope = api.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IEventStore>().AddAsync(published, CancellationToken.None);
    }

    // Its own scope, like a second request: what it finds has to come from the database.
    private async Task<Event?> Find(Guid id)
    {
        await using var scope = api.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IEventStore>().FindAsync(id, CancellationToken.None);
    }
}
