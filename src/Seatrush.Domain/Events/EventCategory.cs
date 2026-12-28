namespace Seatrush.Domain.Events;

public enum EventCategory
{
    Concert,
    Theatre,
    Sports,
    Comedy,
    Festival,
    Other,
}

public static class EventCategories
{
    private static readonly EventCategory[] All = Enum.GetValues<EventCategory>();

    /// <summary>Finds a category by its name, in upper or lower case.</summary>
    public static EventCategory Parse(string? name)
    {
        var wanted = name?.Trim();
        if (string.IsNullOrEmpty(wanted))
            throw new RuleBrokenException("category_required", "Choose a category.");

        // Not Enum.TryParse: it would also accept a number, like "1" for theatre.
        foreach (var category in All)
        {
            if (string.Equals(category.ToString(), wanted, StringComparison.OrdinalIgnoreCase))
                return category;
        }

        throw new RuleBrokenException(
            "category_unknown", $"Choose one of these categories: {string.Join(", ", All).ToLowerInvariant()}.");
    }
}
