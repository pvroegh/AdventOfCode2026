using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Code;

public class Day7(string? filename = null) : BaseDay(filename)
{
    public override string Solution1()
    {
        var nodes = Input.Select(x => new Node(x)).ToList();
        UpdateNodes(nodes);

        var shovelCoords = GetCoordinates("SHOVEL", nodes);

        return $"{shovelCoords.X},{shovelCoords.Y}";
    }

    public override string Solution2()
    {
        var nodes = Input.Select(x => new Node(x)).ToList();
        UpdateNodes(nodes);

        var allChildren = nodes.SelectMany(x => x.Children);
        var nonExisting = allChildren.Where(x => nodes.All(y => y.Location != x.Location)).ToList();

        
        // TODO: reconstruct missing nodes by inferring them.
        var xCoords = GetCoordinates("X", nodes); // Now fails because nodes are missing

        return $"{xCoords.X},{xCoords.Y}";
    }

    private void UpdateNodes(List<Node> nodes)
    {
        const string regexExactCoordinates = @".+ is at (\d+,\d+)";
        const string regexHalfwayBetween = @".+ is between (.+) and (.+)";
        const string regexOffset = @".+ is ([+-]\d+),([+-]\d+) from (.+)";

        foreach (var node in nodes)
        {
            if (Regex.Match(node.Instruction, regexExactCoordinates) is { Success: true } matchExact)
            {
                node.Operation = Operation.ExactCoordinates;
                var coordinates = matchExact.Groups[1].Value.Split(',');
                node.Coordinates = new(int.Parse(coordinates[0]), int.Parse(coordinates[1]));
                continue;
            }

            if (Regex.Match(node.Instruction, regexHalfwayBetween) is { Success: true } matchBetween)
            {
                node.Operation = Operation.HalfwayBetween;
                var betweenA = matchBetween.Groups[1].Value;
                var betweenB = matchBetween.Groups[2].Value;
                if (nodes.Any(x => x.Location == betweenA) && nodes.Any(x => x.Location == betweenB))
                {
                    node.Children =
                    [
                        nodes.First(x => x.Location == betweenA),
                        nodes.First(x => x.Location == betweenB)
                    ];
                }

                continue;
            }

            if (Regex.Match(node.Instruction, regexOffset) is { Success: true } matchOffset)
            {
                node.Operation = Operation.Offset;
                var from = matchOffset.Groups[3].Value;
                if (nodes.Any(x => x.Location == from))
                {
                    node.Children =
                    [
                        nodes.First(x => x.Location == from)
                    ];
                    var offsetX = int.Parse(matchOffset.Groups[1].Value);
                    var offsetY = int.Parse(matchOffset.Groups[2].Value);
                    node.Offset = new(offsetX, offsetY);
                }
            }
        }
    }

    private Coordinate GetCoordinates(string location, List<Node> nodes)
    {
        var node = nodes.First(x => x.Location == location);
        return node.Operation switch
        {
            Operation.ExactCoordinates => node.Coordinates!,
            Operation.Offset => GetCoordinates(node.Children[0].Location, nodes).Add(node.Offset),
            Operation.HalfwayBetween => GetInBetweenCoordinates(node, nodes),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private Coordinate GetInBetweenCoordinates(Node node, List<Node> nodes)
    {
        var posA = GetCoordinates(node.Children[0].Location, nodes);
        var posB = GetCoordinates(node.Children[1].Location, nodes);
        return new Coordinate((posA.X + posB.X) / 2, (posA.Y + posB.Y) / 2);
    }
}

public record Coordinate(int X, int Y)
{
    public Coordinate Add(Coordinate offset) => new Coordinate(X + offset.X, Y + offset.Y);
}

class Node
{
    public Node(string instruction)
    {
        Location = instruction.Split(' ')[0];
        Instruction = instruction;
    }

    public string Location { get; }
    public string Instruction { get; }
    public Coordinate? Coordinates { get; set; } = null;
    public Coordinate Offset { get; set; } = new(0, 0);
    public Operation Operation { get; set; }
    public List<Node> Children { get; set; } = [];
}

enum Operation
{
    ExactCoordinates,
    Offset,
    HalfwayBetween
}