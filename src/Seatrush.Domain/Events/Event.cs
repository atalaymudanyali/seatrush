namespace Seatrush.Domain.Events;

/// <summary>Something people can buy tickets for. If one exists, it followed the rules.</summary>
public sealed class Event
{
    public const int TitleLimit = 200;
    public const int DescriptionLimit = 4000;
    public const int CityLimit = 100;
    public const int VenueLimit = 200;

    // Private, so Publish is the only way to make a new event.
    private Event(
        Guid id, string title, string? description, EventCategory category,
        string city, string venue, DateTimeOffset startsAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Category = category;
        City = city;
        Venue = venue;
        StartsAt = startsAt;
    }

    public Guid Id { get; }
    public string Title { get; }
    public string? Description { get; }
    public EventCategory Category { get; }
    public string City { get; }
    public string Venue { get; }

    /// <summary>Always in UTC, whichever time zone it was published with.</summary>
    public DateTimeOffset StartsAt { get; }

    /// <summary>Checks the rules one by one, and stops at the first broken one.</summary>
    /// <param name="now">Passed in, so a test can choose what time it is.</param>
    public static Event Publish(
        string? title, string? description, string? category,
        string? city, string? venue, DateTimeOffset? startsAt, DateTimeOffset now)
    {
        return new Event(
            Guid.CreateVersion7(),
            Required(title, "title", TitleLimit),
            Optional(description, "description", DescriptionLimit),
            EventCategories.Parse(category),
            Required(city, "city", CityLimit),
            Required(venue, "venue", VenueLimit),
            InTheFuture(startsAt, now));
    }

    private static string Required(string? text, string field, int limit) =>
        Optional(text, field, limit)
        ?? throw new RuleBrokenException($"{field}_required", $"The {field} is missing.");

    /// <summary>Removes spaces at the ends. Only spaces counts as nothing.</summary>
    private static string? Optional(string? text, string field, int limit)
    {
        var trimmed = text?.Trim();
        if (string.IsNullOrEmpty(trimmed))
            return null;

        return trimmed.Length <= limit
            ? trimmed
            : throw new RuleBrokenException($"{field}_too_long", $"The {field} can have at most {limit} characters.");
    }

    private static DateTimeOffset InTheFuture(DateTimeOffset? startsAt, DateTimeOffset now)
    {
        if (startsAt is null)
            throw new RuleBrokenException("start_required", "The start time is missing.");

        return startsAt > now
            ? startsAt.Value.ToUniversalTime()
            : throw new RuleBrokenException("start_not_in_future", "The start time has to be in the future.");
    }
}
