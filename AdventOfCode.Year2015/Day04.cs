using System.Security.Cryptography;
using System.Text;
using AdventOfCode.Common;

namespace AdventOfCode.Year2015;

public class Day04 : IPuzzle
{
    public string FirstChallenge(string input)
    {
        return FindLowestNumber(input, "00000").ToString();
    }

    public string SecondChallenge(string input)
    {
        return FindLowestNumber(input, "000000").ToString();
    }

    private static int FindLowestNumber(string input, string match)
        => Enumerable.Range(0, int.MaxValue)
            .First(i => Convert.ToHexString(
                    MD5.HashData(Encoding.UTF8.GetBytes($"{input}{i}")))
                .StartsWith(match));

}