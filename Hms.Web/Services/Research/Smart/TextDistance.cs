namespace Hms.Web.Services.Research.Smart;

/// <summary>String similarity used for typo tolerance.</summary>
public static class TextDistance
{
    /// <summary>
    /// Levenshtein edit distance (insert, delete, replace = 1 each). Stops early and returns maxDistance + 1
    /// once the distance is certain to exceed maxDistance, which keeps vocabulary scans cheap.
    /// </summary>
    public static int Levenshtein(string a, string b, int maxDistance = int.MaxValue)
    {
        if (a == b)
        {
            return 0;
        }

        if (Math.Abs(a.Length - b.Length) > maxDistance)
        {
            return maxDistance + 1;
        }

        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];
        for (var j = 0; j <= b.Length; j++)
        {
            previous[j] = j;
        }

        for (var i = 1; i <= a.Length; i++)
        {
            current[0] = i;
            var rowMinimum = current[0];
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1), previous[j - 1] + cost);
                rowMinimum = Math.Min(rowMinimum, current[j]);
            }

            if (rowMinimum > maxDistance)
            {
                return maxDistance + 1;
            }

            (previous, current) = (current, previous);
        }

        return previous[b.Length];
    }

    /// <summary>How many typos to forgive for a word: none under 4 letters, 1 for 4-6 letters, 2 for longer words.</summary>
    public static int AllowedTypos(int wordLength) => wordLength switch
    {
        < 4 => 0,
        <= 6 => 1,
        _ => 2
    };
}
