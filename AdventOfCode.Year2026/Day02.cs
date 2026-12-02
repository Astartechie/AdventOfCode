using AdventOfCode.Common;

namespace AdventOfCode.Year2026;

public class Day02 : IPuzzle
{
    private const int MinimumDistance = 1;
    private static readonly int WaypointCount = Enum.GetNames<Waypoint>().Length;

    public string FirstChallenge(string input)
    {
        return GetTotalDistance(input.Select(ParseWaypoint));
    }

    public string SecondChallenge(string input)
    {
        return GetTotalDistance(ImproveInstructions(input.Select(ParseWaypoint)));
    }

    private static string GetTotalDistance(IEnumerable<Waypoint> waypoints)
    {
        var lastWaypoint = Waypoint.Red;
        var totalDistance = 0;
        foreach (var waypoint in waypoints)
        {
            totalDistance += GetDistanceBetweenWaypoints(waypoint, lastWaypoint);
            lastWaypoint = waypoint;
        }

        return totalDistance.ToString();
    }

    private static int GetDistanceBetweenWaypoints(Waypoint waypoint, Waypoint lastWaypoint)
    {
        var distance = waypoint - lastWaypoint;
        return distance < MinimumDistance
            ? distance + WaypointCount
            : distance;
    }

    private static IEnumerable<Waypoint> ImproveInstructions(IEnumerable<Waypoint> waypoints)
    {
        var instructions = waypoints
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count());

        var improvedInstructions = new List<Waypoint>();

        for (var index = 0; index < instructions[Waypoint.Red]; index++)
        {
            improvedInstructions.Add(Waypoint.Red);
        }

        Waypoint[] waypointTypes = [Waypoint.Violet, Waypoint.Blue, Waypoint.Green, Waypoint.Yellow, Waypoint.Orange];
        foreach (var waypointType in waypointTypes)
        {
            if (!instructions.TryGetValue(waypointType, out var count)) continue;

            for (var index = 0; index < count; index++)
            {
                improvedInstructions.Add(waypointType);
            }
        }

        return improvedInstructions;
    }

    private enum Waypoint
    {
        Red = 1,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet
    }

    private static Waypoint ParseWaypoint(char input)
        => input switch
        {
            'r' => Waypoint.Red,
            'o' => Waypoint.Orange,
            'y' => Waypoint.Yellow,
            'g' => Waypoint.Green,
            'b' => Waypoint.Blue,
            'v' => Waypoint.Violet,
        };
}