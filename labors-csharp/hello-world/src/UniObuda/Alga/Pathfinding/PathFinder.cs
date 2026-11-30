namespace HelloWorld.UniObuda.Alga.Pathfinding;

using System;
using System.Collections.Generic;
using System.Text;

public class PathFinder
{

    private readonly Maze map;

    private readonly int[,] distances;

    public PathFinder(Maze map)
    {
        this.map = map;
        distances = new int[map.Width, map.Height];
        ResetDistances();
    }

    private void ResetDistances()
    {
        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
            {
                distances[x, y] = -1;
            }
        }
    }

    // -1: not yet reached (or wall); start distance is 0.
    public int GetDistance(MazeCoord position)
    {
        return distances[position.X, position.Y];
    }

    // BFS / Lee-algorithm. The path includes the start and the goal.
    // If the goal is not reachable, an empty list is returned.
    public List<MazeCoord> FindShortestPath()
    {
        ResetDistances();
        var result = new List<MazeCoord>();
        var start = map.GetStartCoord();
        var goal = map.GetGoalCoord();
        if (start is not null && goal is not null)
        {
            var queue = new Queue<MazeCoord>();
            this.distances[start.X, start.Y] = 0;
            queue.Enqueue(start);
            bool goalReached = false;

            while (queue.Count > 0 && !goalReached)
            {
                MazeCoord current = queue.Dequeue();
                goalReached = current == goal;

                if (!goalReached)
                {
                    foreach (MazeCoord neighbor in this.map.GetNeighbors(current))
                    {
                        if (this.distances[neighbor.X, neighbor.Y] == -1)
                        {
                            this.distances[neighbor.X, neighbor.Y] = this.distances[current.X, current.Y] + 1;
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }

            if (goalReached)
            {
                result = BuildPath(goal);
            }
        }
        return result;
    }

    private List<MazeCoord> BuildPath(MazeCoord goal)
    {
        var path = new List<MazeCoord> { goal };
        MazeCoord current = goal;
        while (this.distances[current.X, current.Y] > 0)
        {
            current = GetPreviousCoord(current);
            path.Add(current);
        }
        path.Reverse();
        return path;
    }

    private MazeCoord GetPreviousCoord(MazeCoord current)
    {
        int previousDistance = this.GetDistance(current) - 1;
        List<MazeCoord> neighbors = this.map.GetNeighbors(current);
        int index = 0;
        // Every reached non-start cell has a neighbor one step closer to the start.
        while (this.GetDistance(neighbors[index]) != previousDistance)
        {
            index++;
        }
        return neighbors[index];
    }

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append("     ");
        for (int x = 0; x < map.Width; x++)
        {
            result.Append(x.ToString().PadLeft(3));
        }
        result.AppendLine();
        for (int y = 0; y < map.Height; y++)
        {
            result.Append(y.ToString().PadLeft(3)).Append("   ");
            for (int x = 0; x < map.Width; x++)
            {
                int distance = distances[x, y];
                string value = map[x, y] == MazeItem.Wall ? MazeSymbol.Wall.ToDisplayString()
                    : (distance == -1 ? ". " : distance.ToString()).PadLeft(3);
                result.Append(value);
            }
            result.AppendLine();
        }
        return result.ToString();
    }

}
