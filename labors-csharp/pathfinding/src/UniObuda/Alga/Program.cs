namespace Pathfinding.UniObuda.Alga;

using Common.UniObuda.Alga;
using System;

public class Program
{

    public static void Main(string[] args)
    {
        AppDecorator.Header("Pathfinding Demo - BFS / Lee");

        Maze map = CreateMaze();
        // Maze map = CreateSpaciousMaze();

        Console.WriteLine(map.ToString());
        Console.WriteLine($"      {MazeSymbol.Start.ToDisplayString()} = start    " +
            $"{MazeSymbol.Goal.ToDisplayString()} = goal    " +
            $"{MazeSymbol.Path.ToDisplayString()} = path    " +
            $"{MazeSymbol.Wall.ToDisplayString()} = wall\n");

        var finder = new PathFinder(map);
        var path = finder.FindShortestPath();

        if (path.Count == 0)
        {
            Console.WriteLine("The goal cannot be reached.");
        }
        else
        {
            Console.WriteLine($"Shortest path: {path.Count - 1} steps\n");
            Console.WriteLine(map.ToString(path));
        }

        Console.WriteLine("Distance map (the number of steps from the start)\n");
        Console.Write(finder.ToString());
    }

    public static Maze CreateMaze()
    {
        string[] layout =
        {
            "###############################",
            "#S#...........#...........#...#",
            "#.#####.#####.#.#.#######.#.#.#",
            "#.....#.#...#.#.........#...#.#",
            "#####.#.###.#.#.#.#.#########.#",
            "#...#...#...#...#.#.......#...#",
            "#.#######.#######.###.###.#.###",
            "#.#...........#...#.....#...#.#",
            "#.#.#####.###.#.###.###.#####.#",
            "#...#.......#...#...#.#.#.....#",
            "#.#########.#####.###.#.###.###",
            "#.#...#...#.......#...#...#...#",
            "#.#.#.#.#.#######.#.#.###.###.#",
            "#...#...#.........#.#........G#",
            "###############################"
        };

        return CreateFromLayout(layout);
    }

    public static Maze CreateSpaciousMaze()
    {
        // Többségében keskeny folyosók, köztük három 5x5-ös terem.
        string[] layout =
        {
            "###################################",
            "#S..#.........#.....#.............#",
            "###.#.#######.#.#.#.###########.###",
            "#.#.......#...#.#.#...........#...#",
            "#.#.....#.#.#####.###########.#.#.#",
            "#.#.......#.#.....#.........#.#.#.#",
            "#.#.....###.#.#.###.#####.#.#.###.#",
            "#.........#.#.#.....#...#.#.#...#.#",
            "#.#######.#.###.....#.#.#.#.###.#.#",
            "#...#...#.#.#.........#.#.#...#.#.#",
            "###.#.###.#.#.#.....###.#.###.#.#.#",
            "#.#...#...#.#.#.......#.#.........#",
            "#.###.#.###.#.###.###.#####.....#.#",
            "#...#.#...#.#.#...#.#...#.........#",
            "#.#.#.###.#.#.#.###.###.#.#.....###",
            "#.#...#.#...#.........#.#.........#",
            "#.#####.###############.#.#.#####.#",
            "#.......................#.#......G#",
            "###################################"
        };
        return CreateFromLayout(layout);
    }

    private static Maze CreateFromLayout(string[] layout)
    {
        var map = new Maze(layout[0].Length, layout.Length);
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                switch (layout[y][x])
                {
                    case '#':
                        map.SetWall(new MazeCoord(x, y));
                        break;
                    case 'S':
                        map.SetStart(new MazeCoord(x, y));
                        break;
                    case 'G':
                        map.SetGoal(new MazeCoord(x, y));
                        break;
                }
            }
        }
        return map;
    }

}
