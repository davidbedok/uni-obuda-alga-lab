namespace HelloWorld.Tests.UniObuda.Alga.Pathfinding;

using System;
using System.Linq;
using HelloWorld.UniObuda.Alga.Pathfinding;

public class PathFinderTest
{
    [Test]
    public void SpaciousMazeFindsShortestRouteThroughRooms()
    {
        var map = DemoPathFinder.CreateSpaciousMaze();
        var finder = new PathFinder(map);

        var path = finder.FindShortestPath();

        Assert.That(map.Width, Is.EqualTo(35));
        Assert.That(map.Height, Is.EqualTo(19));
        Assert.That(path[0], Is.EqualTo(map.GetStartCoord()));
        Assert.That(path[^1], Is.EqualTo(map.GetGoalCoord()));
        Assert.That(path.Count - 1, Is.EqualTo(96));
        for (int i = 1; i < path.Count; i++)
        {
            Assert.That(map.GetNeighbors(path[i - 1]), Does.Contain(path[i]));
            Assert.That(finder.GetDistance(path[i]), Is.EqualTo(i));
        }
        // Három 5x5-ös terem, amelyeken a megtalált út is áthalad.
        MazeCoord[] roomCorners = { new MazeCoord(3, 3), new MazeCoord(15, 7), new MazeCoord(27, 11) };
        foreach (MazeCoord corner in roomCorners)
        {
            for (int y = corner.Y; y < corner.Y + 5; y++)
            {
                for (int x = corner.X; x < corner.X + 5; x++)
                {
                    Assert.That(map[x, y], Is.EqualTo(MazeItem.Empty));
                }
            }
            Assert.That(path.Count(coord => coord.X >= corner.X && coord.X < corner.X + 5
                && coord.Y >= corner.Y && coord.Y < corner.Y + 5), Is.GreaterThanOrEqualTo(5));
        }
    }

    [Test]
    public void DemoMazeHasAValidShortestPathAndWallBorder()
    {
        var map = DemoPathFinder.CreateMaze();
        var finder = new PathFinder(map);

        var path = finder.FindShortestPath();

        Assert.That(path.Count - 1, Is.EqualTo(52));
        Assert.That(path[0], Is.EqualTo(new MazeCoord(1, 1)));
        Assert.That(path[^1], Is.EqualTo(new MazeCoord(29, 13)));
        Assert.That(finder.GetDistance(new MazeCoord(29, 13)), Is.EqualTo(52));
        for (int i = 1; i < path.Count; i++)
        {
            Assert.That(map.GetNeighbors(path[i - 1]), Does.Contain(path[i]));
        }
        for (int x = 0; x < map.Width; x++)
        {
            Assert.That(map[x, 0], Is.EqualTo(MazeItem.Wall));
            Assert.That(map[x, map.Height - 1], Is.EqualTo(MazeItem.Wall));
        }
        for (int y = 0; y < map.Height; y++)
        {
            Assert.That(map[0, y], Is.EqualTo(MazeItem.Wall));
            Assert.That(map[map.Width - 1, y], Is.EqualTo(MazeItem.Wall));
        }
    }

    [Test]
    public void ChoosesShorterLowerDetourDespiteCheckingUpFirst()
    {
        var map = new Maze(30, 15);
        map.SetStart(new MazeCoord(3, 9));
        map.SetGoal(new MazeCoord(26, 9));
        for (int y = 2; y <= 11; y++)
        {
            map.SetWall(new MazeCoord(14, y));
        }

        var path = new PathFinder(map).FindShortestPath();

        // Alul 23 + 3 + 3 = 29 lépés, felül 23 + 8 + 8 = 39 lépés.
        Assert.That(path.Count - 1, Is.EqualTo(29));
        Assert.That(path, Does.Contain(new MazeCoord(14, 12)));
        Assert.That(path, Does.Not.Contain(new MazeCoord(14, 1)));
    }

    [Test]
    public void FindsShortestDetourOnRectangularMap()
    {
        var map = new Maze(5, 3);
        map.SetStart(new MazeCoord(0, 0));
        map.SetGoal(new MazeCoord(4, 0));
        map.SetWall(new MazeCoord(2, 0));
        map.SetWall(new MazeCoord(2, 1));
        var finder = new PathFinder(map);

        var path = finder.FindShortestPath();

        Assert.That(path.Count - 1, Is.EqualTo(8));
        Assert.That(path[0], Is.EqualTo(new MazeCoord(0, 0)));
        Assert.That(path[^1], Is.EqualTo(new MazeCoord(4, 0)));
        Assert.That(finder.GetDistance(new MazeCoord(4, 0)), Is.EqualTo(8));
        Assert.That(path.Distinct().Count(), Is.EqualTo(path.Count));
        for (int i = 0; i < path.Count; i++)
        {
            var current = path[i];
            Assert.That(map[current], Is.Not.EqualTo(MazeItem.Wall));
            Assert.That(finder.GetDistance(current), Is.EqualTo(i));
            if (i > 0)
            {
                var previous = path[i - 1];
                Assert.That(Math.Abs(current.X - previous.X) + Math.Abs(current.Y - previous.Y), Is.EqualTo(1));
            }
        }

        string drawing = map.ToString(path);
        Assert.That(drawing.Split("[-]", StringSplitOptions.None).Length - 1, Is.EqualTo(path.Count - 2));
        Assert.That(drawing, Does.Contain("[S]"));
        Assert.That(drawing, Does.Contain("[G]"));
        Assert.That(map.ToString(), Does.Not.Contain("[-]"));
    }

    [Test]
    public void CannotMoveDiagonallyThroughWalls()
    {
        var map = new Maze(2, 2);
        map.SetStart(new MazeCoord(0, 0));
        map.SetGoal(new MazeCoord(1, 1));
        map.SetWall(new MazeCoord(1, 0));
        map.SetWall(new MazeCoord(0, 1));
        var finder = new PathFinder(map);

        Assert.That(finder.FindShortestPath(), Is.Empty);
        Assert.That(finder.GetDistance(new MazeCoord(0, 0)), Is.Zero);
        Assert.That(finder.GetDistance(new MazeCoord(1, 1)), Is.EqualTo(-1));
    }

    [TestCase(5, 1)]
    [TestCase(1, 5)]
    public void HandlesSingleRowAndSingleColumn(int width, int height)
    {
        var map = new Maze(width, height);
        map.SetStart(new MazeCoord(0, 0));
        map.SetGoal(new MazeCoord(width - 1, height - 1));

        Assert.That(new PathFinder(map).FindShortestPath().Count, Is.EqualTo(5));
    }

    [Test]
    public void RepeatedSearchResetsDistancesAfterMapChanges()
    {
        var map = new Maze(3, 1);
        map.SetStart(new MazeCoord(0, 0));
        map.SetGoal(new MazeCoord(2, 0));
        var finder = new PathFinder(map);
        Assert.That(finder.FindShortestPath().Count, Is.EqualTo(3));

        map.SetWall(new MazeCoord(1, 0));

        Assert.That(finder.FindShortestPath(), Is.Empty);
        Assert.That(finder.GetDistance(new MazeCoord(2, 0)), Is.EqualTo(-1));
    }

    [Test]
    public void FindsStartAndGoalCoordinates()
    {
        var map = new Maze(3, 2);
        map.SetStart(new MazeCoord(0, 0));
        map.SetGoal(new MazeCoord(2, 1));

        Assert.That(map.GetStartCoord(), Is.EqualTo(new MazeCoord(0, 0)));
        Assert.That(map.GetGoalCoord(), Is.EqualTo(new MazeCoord(2, 1)));
    }

    [TestCase(false, false)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    public void MissingEndpointReturnsEmptyPath(bool hasStart, bool hasGoal)
    {
        var map = new Maze(3, 2);
        if (hasStart)
        {
            map.SetStart(new MazeCoord(0, 0));
        }
        if (hasGoal)
        {
            map.SetGoal(new MazeCoord(2, 1));
        }

        Assert.That(map.GetStartCoord() is not null, Is.EqualTo(hasStart));
        Assert.That(map.GetGoalCoord() is not null, Is.EqualTo(hasGoal));
        Assert.That(new PathFinder(map).FindShortestPath(), Is.Empty);
    }
}
