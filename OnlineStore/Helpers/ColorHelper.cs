namespace OnlineStore.Helpers;

public static class ColorHelper
{
    private static readonly Dictionary<string, string> HexByName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Black"] = "#1a1a1a",
        ["White"] = "#ffffff",
        ["Grey"] = "#808080",
        ["Gray"] = "#808080",
        ["Beige"] = "#c4a882",
        ["Navy"] = "#1e3a5f",
        ["Olive"] = "#6b7c4d",
        ["Mint"] = "#98d8c8",
        ["Lavender"] = "#c8b6d8",
        ["Light Grey"] = "#d9d9d9",
        ["Blue"] = "#4a6cf7",
        ["Brown"] = "#8b4513",
        ["Red"] = "#c0392b",
        ["Pink"] = "#f4a7b9"
    };

    public static string ToHex(string colorName) =>
        HexByName.TryGetValue(colorName, out var hex) ? hex : "#808080";

    public static IReadOnlyList<string> KnownColorNames { get; } =
        HexByName.Keys
            .Where(name => !string.Equals(name, "Gray", StringComparison.OrdinalIgnoreCase))
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();
}
