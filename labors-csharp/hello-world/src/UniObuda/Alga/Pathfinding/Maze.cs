namespace HelloWorld.UniObuda.Alga.Pathfinding;

using System;
using System.Collections.Generic;
using System.Text;

public class Maze
{

    private int width;
    private int height; 

    private readonly MazeItem[,] grid;

    public int Width { get => width; }
    public int Height { get => height; }

    public MazeItem this[int x, int y]
    {
        get { return this.grid[x, y]; }
    }

    public MazeItem this[MazeCoord position]
    {
        get { return this[position.X, position.Y]; }
    }

    public Maze(int width, int height)
    {
        this.grid = new MazeItem[width, height];
        this.width = width;
        this.height = height;
    }

    private static readonly MazeCoord[] directions =
    {
        new MazeCoord(0, -1), new MazeCoord(1, 0), new MazeCoord(0, 1), new MazeCoord(-1, 0)
    };

    public void SetStart(MazeCoord position)
    {
        this.SetItem(position, MazeItem.Start);
    }

    public void SetGoal(MazeCoord position)
    {
        this.SetItem(position, MazeItem.Goal);
    }

    public void SetWall(MazeCoord position)
    {
        this.SetItem(position, MazeItem.Wall);
    }

    private void SetItem(MazeCoord position, MazeItem item)
    {
        this.grid[position.X, position.Y] = item;
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public List<MazeCoord> GetNeighbors(MazeCoord position)
    {
        var neighbors = new List<MazeCoord>();
        foreach (var direction in directions)
        {
            int x = position.X + direction.X;
            int y = position.Y + direction.Y;
            var neighbor = new MazeCoord(x, y);
            if (IsInside(x, y) && this[neighbor] != MazeItem.Wall)
            {
                neighbors.Add(neighbor);
            }
        }
        return neighbors;
    }

    public MazeCoord? GetStartCoord()
    {
        return FindPosition(MazeItem.Start);
    }

    public MazeCoord? GetGoalCoord()
    {
        return FindPosition(MazeItem.Goal);
    }

    private MazeCoord? FindPosition(MazeItem item)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (grid[x, y] == item)
                {
                    return new MazeCoord(x, y);
                }
            }
        }
        return null;
    }

    public override string ToString()
    {
        return ToString(Array.Empty<MazeCoord>());
    }

    public string ToString(IEnumerable<MazeCoord> path)
    {
        var pathPositions = new HashSet<MazeCoord>(path);

        var result = new StringBuilder();
        result.Append("     ");
        for (int x = 0; x < Width; x++)
        {
            result.Append(x.ToString().PadLeft(3));
        }
        result.AppendLine();
        for (int y = 0; y < Height; y++)
        {
            result.Append(y.ToString().PadLeft(3)).Append("   ");
            for (int x = 0; x < Width; x++)
            {
                MazeSymbol symbol = grid[x, y] switch
                {
                    MazeItem.Start => MazeSymbol.Start,
                    MazeItem.Goal => MazeSymbol.Goal,
                    MazeItem.Wall => MazeSymbol.Wall,
                    _ => pathPositions.Contains(new MazeCoord(x, y)) ? MazeSymbol.Path : MazeSymbol.Empty
                };
                result.Append(symbol.ToDisplayString());
            }
            result.AppendLine();
        }

        return result.ToString();
    }

}
