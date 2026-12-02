using AdventOfCode.Common;

namespace AdventOfCode.Year2015;

public class Day03 : IPuzzle
{
    public string FirstChallenge(string input)
    {
        return FollowInstructions(input.Select(ParseDirection)).Count.ToString();
    }

    public string SecondChallenge(string input)
    {
        var instructions = input.Select(ParseDirection).ToList();

        var santaVisitedPositions = FollowInstructions(instructions.Where((_, index) => index % 2 == 0));
        var roboSantaVisitedPositions = FollowInstructions(instructions.Where((_, index) => index % 2 == 1));

        var combined = new HashSet<Position>();
        foreach (var position in santaVisitedPositions)
        {
            combined.Add(position);
        }

        foreach (var position in roboSantaVisitedPositions)
        {
            combined.Add(position);
        }

        return combined.Count.ToString();
    }

    private static HashSet<Position> FollowInstructions(IEnumerable<Direction> instructions)
    {
        var lastPosition = new Position(0, 0);
        var visitedLocations = new HashSet<Position>
        {
            lastPosition
        };

        foreach (var direction in instructions)
        {
            var currentPosition = lastPosition + direction;
            visitedLocations.Add(currentPosition);
            lastPosition = currentPosition;
        }

        return visitedLocations;
    }

    private static Direction ParseDirection(char input)
        => input switch
        {
            '>' => new Direction(1, 0),
            '<' => new Direction(-1, 0),
            '^' => new Direction(0, -1),
            'v' => new Direction(0, 1)
        };

    private record Direction(int X, int Y);

    private record Position(int X, int Y)
    {
        public static Position operator +(Position left, Direction right)
            => new(left.X + right.X, left.Y + right.Y);
    }
}