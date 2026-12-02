using AdventOfCode.Common;

namespace AdventOfCode.Year2015;

public class Day05 : IPuzzle
{
    private const string Vowels = "aeiou";
    private static readonly string[] Forbidden = ["ab", "cd", "pq", "xy"];

    public string FirstChallenge(string input)
    {
        return input
            .Split(Environment.NewLine)
            .Count(s => HasAtLeastThreeVowels(s) && HasADoubleLetter(s) && IsForbiddenFree(s))
            .ToString();
    }

    public string SecondChallenge(string input)
    {
        return input
            .Split(Environment.NewLine)
            .Count(s => HasRepeatedPairWithoutOverlap(s) && HasRepeatedWithGap(s))
            .ToString();
    }

    public bool HasAtLeastThreeVowels(string input)
        => input.Count(c => Vowels.Contains(c)) >= 3;

    public bool HasADoubleLetter(string input)
        => input.Zip(input.Skip(1), (a, b) => a == b).Any(x => x);

    public bool IsForbiddenFree(string input)
        => !Forbidden.Any(input.Contains);

    public bool HasRepeatedPairWithoutOverlap(string input)
        => Enumerable.Range(0, input.Length - 1)
            .Any(i => input.IndexOf(input.Substring(i, 2), i + 2) >= 0);

    public bool HasRepeatedWithGap(string input)
        => Enumerable.Range(0, input.Length - 2)
            .Any(i => input[i] == input[i + 2]);
}