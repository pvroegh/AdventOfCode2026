using System.Diagnostics;
using System.Net.NetworkInformation;

namespace AdventOfCode2026.Code;

public class Day6(string? filename = null) : BaseDay(filename)
{
    public override string Solution1()
    {
        var graph = CreateGraph();

        while (graph.Nodes.Count > 1)
        {
            graph.StripEdge();
        }

        return graph.Nodes.First().Value.ToString();
    }

    override public string Solution2()
    {
        var graph = CreateGraph();
        var grid = new Grid(graph);

        if (IsGridOrientedCorrectly(grid, out var offset)) goto Escape;

        grid.Rotate90();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;

        grid.Rotate90();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;
        
        grid.Rotate90();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;

        grid.FlipHorizontal();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;

        grid.Rotate90();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;

        grid.Rotate90();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;

        grid.Rotate90();
        if (IsGridOrientedCorrectly(grid, out offset)) goto Escape;

        throw new InvalidOperationException("Could not orient grid correctly");

    Escape:
        var node2026 = grid.FindById(2026);
        return $"{node2026.X + offset.OffsetX},{node2026.Y + offset.OffsetY}";
    }

    private bool IsGridOrientedCorrectly(Grid grid, out (int OffsetX, int OffsetY) offset)
    {
        var light1 = grid.FindById(1);
        var light2 = grid.FindById(2);
        var light3 = grid.FindById(3);

        var offsetX = 47 - light1.X;
        var offsetY = 30 - light1.Y;

        offset = (offsetX, offsetY);
    
        return light2.X + offsetX == 29 &&
               light2.Y + offsetY == 59 &&
               light3.X + offsetX == 56 &&
               light3.Y + offsetY == 35;
    }

    private Graph CreateGraph()
    {
        var graph = new Graph();
        foreach (var line in Input)
        {
            var parts = line.Split("-");
            var from = int.Parse(parts[0]);
            var connections = parts[1].Split(",").Select(int.Parse);
            foreach (var to in connections)
            {
                graph.Connect(from, to);
            }
        }

        return graph;
    }

    private class Graph
    {
        private readonly Dictionary<int, Node> _nodes = [];

        public IReadOnlyCollection<Node> Nodes => _nodes.Values;

        public Node GetOrAddNode(int id)
        {
            if (!_nodes.TryGetValue(id, out var node))
            {
                node = new Node(id);
                _nodes.Add(id, node);
            }

            return node;
        }

        public void Connect(int from, int to)
        {
            var a = GetOrAddNode(from);
            var b = GetOrAddNode(to);

            a.AddConnection(b);
            b.AddConnection(a);
        }

        public void StripEdge()
        {
            // Edge nodes are those with 2 (corners) or 3 (sides) connections
            var edgeNodes = _nodes.Where(x => x.Value.Connections.Count is 2 or 3).ToArray();
            foreach (var edgeNode in edgeNodes)
            {
                RemoveNode(edgeNode.Value);
            }
        }

        public void RemoveNode(Node nodeToRemove)
        {
            foreach (var node in _nodes)
            {
                node.Value.Connections.Remove(nodeToRemove);
            }
            _nodes.Remove(nodeToRemove.Value);
        }
    }

    private class Node(int value)
    {
        public int Value { get; } = value;
        public HashSet<Node> Connections { get; } = [];

        public void AddConnection(Node node)
        {
            Connections.Add(node);
        }

        public Dictionary<Node, int> GetDistances()
        {
            var distances = new Dictionary<Node, int>
            {
                [this] = 0
            };

            var queue = new Queue<Node>();
            queue.Enqueue(this);

            while (queue.TryDequeue(out var current))
            {
                foreach (var next in current.Connections)
                {
                    if (distances.TryAdd(next, distances[current] + 1))
                        queue.Enqueue(next);
                }
            }

            return distances;
        }
    }

    private class Grid
    {
        public int Width;
        public int Height;

        private Node[,] _cells;

        public Grid(Graph graph)
        {
            // Assuming the grid is square.
            Width = (int)Math.Sqrt(graph.Nodes.Count);
            Height = Width;
            _cells = new Node[Width, Height];

            var corners = graph.Nodes.Where(x => x.Connections.Count == 2).ToArray();
            var corner1 = corners[0];
            var distances1 = corner1.GetDistances();

            var corner2 = corners
                .Where(n => n != corner1)
                .MinBy(n => distances1[n])!;
            var distances2 = corner2.GetDistances();

            foreach (var node in graph.Nodes)
            {
                var x = (distances1[node] - distances2[node] + Width - 1) / 2;
                var y = distances1[node] - x;

                _cells[x, y] = node;
            }
        }

        public (int X, int Y) FindById(int id)
        {
            for (var x = 0; x < Width; x++)
            {
                for (var y = 0; y < Height; y++)
                {
                    if (_cells[x, y].Value == id)
                        return (x, y);
                }
            }
            throw new Exception($"Node with id {id} not found in grid.");
        }

        public void Rotate90()
        {
            var newCells = new Node[Height, Width];
            for (var x = 0; x < Width; x++)
            {
                for (var y = 0; y < Height; y++)
                {
                    newCells[y, Width - 1 - x] = _cells[x, y];
                }
            }
            _cells = newCells;
        }

        public void FlipHorizontal()
        {
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width / 2; x++)
                {
                    var temp = _cells[x, y];
                    _cells[x, y] = _cells[Width - 1 - x, y];
                    _cells[Width - 1 - x, y] = temp;
                }
            }
        }
    }
}


