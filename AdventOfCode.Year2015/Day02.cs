using AdventOfCode.Common;

namespace AdventOfCode.Year2015;

public class Day02 : IPuzzle
{
    private const string DimensionSeparator = "x";
    private const int SidesInPair = 2;

    public string FirstChallenge(string input)
    {
        return input
            .Split(Environment.NewLine)
            .Select(ParsePresent)
            .Sum(CalculateWrappingPaper)
            .ToString();
    }

    public string SecondChallenge(string input)
    {
        return input
            .Split(Environment.NewLine)
            .Select(ParsePresent)
            .Sum(CalculateRibbon)
            .ToString();
    }

    private static Present ParsePresent(string line)
    {
        var data = line.Split(DimensionSeparator);
        return new Present(
            int.Parse(data[0]),
            int.Parse(data[1]),
            int.Parse(data[2])
        );
    }

    private static int CalculateWrappingPaper(Present present)
    {
        var lwSide = present.Length * present.Width;
        var whSide = present.Width * present.Height;
        var hlSide = present.Height * present.Length;

        var smallestSide = Math.Min(lwSide, Math.Min(whSide, hlSide));
        return
            SidesInPair * lwSide + 
            SidesInPair * whSide +
            SidesInPair * hlSide +
            smallestSide;
    }

    private static int CalculateRibbon(Present present)
    {
        var volume = present.Length * present.Width * present.Height;

        int[] dimensions = [present.Length, present.Width, present.Height];
        var smallestDimensions = dimensions.Order().Take(2).ToArray();

        return 
            SidesInPair * smallestDimensions[0] + 
            SidesInPair * smallestDimensions[1] +
            volume;
    }

    private record Present(int Length, int Width, int Height);
}