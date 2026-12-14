namespace PatternRecognition.Core;

/// <summary>A pattern with the name it is shown under.</summary>
public sealed record NamedPattern(string Name, SpinPattern Pattern);

/// <summary>The five patterns from the original application.</summary>
public static class StoredPatterns
{
    /// <summary>The letter B.</summary>
    public static NamedPattern B { get; } = new("B", SpinPattern.Parse(
        "..+++++...",
        "..++..++..",
        "..++..++..",
        "..++..++..",
        "..+++++...",
        "..+++++...",
        "..++..++..",
        "..++..++..",
        "..++..++..",
        "..+++++..."));

    /// <summary>The letter H.</summary>
    public static NamedPattern H { get; } = new("H", SpinPattern.Parse(
        "++......++",
        "++......++",
        "++......++",
        "++......++",
        "++++++++++",
        "++++++++++",
        "++......++",
        "++......++",
        "++......++",
        "++......++"));

    /// <summary>The letter C.</summary>
    public static NamedPattern C { get; } = new("C", SpinPattern.Parse(
        "..++++++..",
        ".+++++++..",
        ".+++......",
        ".++.......",
        ".++.......",
        ".++.......",
        ".++.......",
        ".+++......",
        ".+++++++..",
        "..++++++.."));

    /// <summary>The letter A.</summary>
    public static NamedPattern A { get; } = new("A", SpinPattern.Parse(
        "....++....",
        "...++++...",
        "..++..++..",
        ".++....++.",
        ".++++++++.",
        "++++++++++",
        "+++....+++",
        "++......++",
        "++......++",
        "++......++"));

    /// <summary>The robot figure.</summary>
    public static NamedPattern Robot { get; } = new("Robot", SpinPattern.Parse(
        "....++....",
        "...+..+...",
        "...++++...",
        "....++....",
        "....++....",
        "...++++...",
        "..+.++.+..",
        "....++....",
        "...+..+...",
        "..+....+.."));

    /// <summary>All five patterns, in the order the original application numbered them.</summary>
    public static IReadOnlyList<NamedPattern> All { get; } = [B, H, C, A, Robot];
}