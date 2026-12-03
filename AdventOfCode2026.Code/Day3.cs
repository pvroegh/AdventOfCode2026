namespace AdventOfCode2026.Code;

public class Day3(string? filename = null) : BaseDay(filename)
{
    public override string Solution1()
    {
        var count = 0;
        char[][] grid = [.. Input.Select(line => line.ToCharArray())];
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                if (grid[y][x] == '#')
                {
                    count += CountSquares(grid, x, y);
                }
            }
        }

        return count.ToString();
    }

    private int CountSquares(char[][] grid, int x, int y)
    {
        var count = 0;
        for (var xTopRight = x + 1; xTopRight < grid[y].Length; xTopRight++)
        {
            if (grid[y][xTopRight] == '#')
            {
                count += IsSquare(grid, xTopRight, y, xTopRight - x + 1) ? 1 : 0;
            }
        }
        return count;
    }

    private bool IsSquare(char[][] grid, int topRightX, int topRightY, int size) =>
        (topRightY + (size - 1) < grid.Length &&
        grid[topRightY + size - 1][topRightX] == '#' &&
        grid[topRightY + (size - 1)][topRightX - (size - 1)] == '#');
    


    public override string Solution2()
    {
        var count = 0;
        char[][] grid = [.. Input.Select(line => line.ToCharArray())];
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                if (grid[y][x] == '#')
                {
                    count += CountSquares(grid, x, y);
                    count += CountRotatedSquares(grid, x, y);
                }
            }
        }

        return count.ToString();
    }

    private int CountRotatedSquares(char[][] grid, int x, int y)
    {
        var count = 0;
        for (var nextY = y + 1; nextY < grid.Length; nextY++)
        {
            for (var nextX = x + 1; nextX < grid[nextY].Length; nextX++)
            {
                if (grid[nextY][nextX] == '#')
                {
                    var offsetX = nextX - x;
                    var offsetY = nextY - y;
                    count += IsRotatedSquare(grid, x, y, nextX, nextY, offsetX, offsetY) ? 1 : 0;
                }
            }
        }


        return count;
    }

    private bool IsRotatedSquare(char[][] grid, int xFirstCorner, int yFirstCorner, int xSecondCorner, int ySecondCorner, int offsetX, int offsetY)
    {
        return (yFirstCorner + offsetX < grid.Length &&
                xFirstCorner - offsetY >= 0 &&
                ySecondCorner + offsetX < grid.Length &&
                xSecondCorner - offsetY >= 0 &&
                grid[yFirstCorner + offsetX][xFirstCorner - offsetY] == '#' &&
                grid[ySecondCorner + offsetX][xSecondCorner - offsetY] == '#');
    }
}
