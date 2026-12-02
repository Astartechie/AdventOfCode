
using AdventOfCode.Common;

namespace AdventOfCode.Year2026;

public class Day01 : IPuzzle
{
    private const int RequiredIdCount = 3;

    public string FirstChallenge(string input)
    {
        return input.Split(Environment.NewLine)
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count())
            .OrderByDescending(x => x.Value)
            .Take(RequiredIdCount)
            .Select(x => x.Key)
            .Aggregate((a, b) => a * b)
            .ToString();
    }

    public string SecondChallenge(string input)
    {
        return input.Split(Environment.NewLine)
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count())
            .OrderBy(x => x.Value)
            .Take(RequiredIdCount)
            .Select(x => x.Key)
            .Aggregate((a, b) => a * b)
            .ToString();
    }

}
