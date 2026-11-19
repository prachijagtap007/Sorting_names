namespace DyeDurham.NameSorting;

public static class NameSorter
{
    private static readonly StringComparer NamePartComparer = StringComparer.OrdinalIgnoreCase;

    public static string[] Sort(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        ICollection<ParsedName> names = new List<ParsedName>();
        var lineNumber = 0;

        foreach (var line in lines)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length is < 2 or > 4)
            {
                throw new FormatException(
                    $"Line {lineNumber} has {parts.Length} name parts; expected 2 to 4.");
            }

            names.Add(new ParsedName(
                LastName: parts[^1],
                GivenNames: parts[..^1],
                DisplayName: line.Trim()));
        }

        return names
            .OrderBy(name => name, ParsedNameComparer.Instance)
            .Select(name => name.DisplayName)
            .ToArray();
    }

    private sealed record ParsedName(string LastName, string[] GivenNames, string DisplayName);

    private sealed class ParsedNameComparer : IComparer<ParsedName>
    {
        public static ParsedNameComparer Instance { get; } = new();

        public int Compare(ParsedName? left, ParsedName? right)
        {
            if (ReferenceEquals(left, right))
            {
                return 0;
            }

            if (left is null)
            {
                return -1;
            }

            if (right is null)
            {
                return 1;
            }

            var lastNameComparison = NamePartComparer.Compare(left.LastName, right.LastName);
            if (lastNameComparison != 0)
            {
                return lastNameComparison;
            }

            var sharedGivenNameCount = Math.Min(left.GivenNames.Length, right.GivenNames.Length);
            for (var index = 0; index < sharedGivenNameCount; index++)
            {
                var givenNameComparison = NamePartComparer.Compare(
                    left.GivenNames[index],
                    right.GivenNames[index]);

                if (givenNameComparison != 0)
                {
                    return givenNameComparison;
                }
            }

            return left.GivenNames.Length.CompareTo(right.GivenNames.Length);
        }
    }
}
