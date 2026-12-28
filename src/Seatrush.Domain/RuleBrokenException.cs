namespace Seatrush.Domain;

/// <summary>
/// Someone asked for something our rules don't allow. The code is for programs and never
/// changes. The message is for people and may be reworded.
/// </summary>
public sealed class RuleBrokenException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
