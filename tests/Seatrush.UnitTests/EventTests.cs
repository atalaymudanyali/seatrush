using Seatrush.Domain;
using Seatrush.Domain.Events;

namespace Seatrush.UnitTests;

public class EventTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_valid_event_keeps_what_it_was_given_without_spaces_at_the_ends()
    {
        var published = Publish(title: "  Jazz Night ", category: "CONCERT", city: " Izmir ");

        Assert.Equal("Jazz Night", published.Title);
        Assert.Equal(EventCategory.Concert, published.Category);
        Assert.Equal("Izmir", published.City);
        Assert.Equal("Harbour Hall", published.Venue);
        Assert.NotEqual(Guid.Empty, published.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_text_cannot_be_missing_or_only_spaces(string? nothing)
    {
        AssertBroken("title_required", () => Publish(title: nothing));
        AssertBroken("category_required", () => Publish(category: nothing));
        AssertBroken("city_required", () => Publish(city: nothing));
        AssertBroken("venue_required", () => Publish(venue: nothing));

        // The description is the only one that may be left out.
        Assert.Null(Publish(description: nothing).Description);
    }

    [Fact]
    public void Text_may_be_as_long_as_its_limit_but_no_longer()
    {
        Publish(title: Letters(200), description: Letters(4000), city: Letters(100), venue: Letters(200));

        AssertBroken("title_too_long", () => Publish(title: Letters(201)));
        AssertBroken("description_too_long", () => Publish(description: Letters(4001)));
        AssertBroken("city_too_long", () => Publish(city: Letters(101)));
        AssertBroken("venue_too_long", () => Publish(venue: Letters(201)));
    }

    [Theory]
    [InlineData("opera")]
    [InlineData("1")]
    [InlineData("concert,theatre")]
    public void The_category_has_to_be_on_our_list(string category) =>
        AssertBroken("category_unknown", () => Publish(category: category));

    [Fact]
    public void The_start_time_cannot_be_missing() =>
        AssertBroken("start_required", () =>
            Event.Publish("Jazz Night", null, "concert", "Izmir", "Harbour Hall", startsAt: null, Now));

    [Fact]
    public void The_start_time_is_kept_in_UTC()
    {
        var eightInIstanbul = new DateTimeOffset(2027, 2, 1, 20, 0, 0, TimeSpan.FromHours(3));

        var startsAt = Publish(startsAt: eightInIstanbul).StartsAt;

        Assert.Equal(new DateTime(2027, 2, 1, 17, 0, 0), startsAt.DateTime);
        Assert.Equal(TimeSpan.Zero, startsAt.Offset);
    }

    [Fact]
    public void An_event_cannot_start_in_the_past()
    {
        AssertBroken("start_not_in_future", () => Publish(startsAt: Now.AddDays(-1)));
        AssertBroken("start_not_in_future", () => Publish(startsAt: Now));
    }

    /// <summary>Publishes a valid event. A test changes only the part it's about.</summary>
    private static Event Publish(
        string? title = "Jazz Night", string? description = "Two hours of live jazz.",
        string? category = "concert", string? city = "Izmir", string? venue = "Harbour Hall",
        DateTimeOffset? startsAt = null) =>
        Event.Publish(title, description, category, city, venue, startsAt ?? Now.AddDays(1), Now);

    private static void AssertBroken(string code, Action action) =>
        Assert.Equal(code, Assert.Throws<RuleBrokenException>(action).Code);

    private static string Letters(int count) => new('a', count);
}
