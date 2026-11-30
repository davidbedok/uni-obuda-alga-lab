namespace HelloWorld.UniObuda.Alga.Pathfinding;

public static class MazeSymbolExtensions
{
    public static string ToDisplayString(this MazeSymbol symbol)
    {
        return symbol switch
        {
            MazeSymbol.Start => "[S]",
            MazeSymbol.Goal => "[G]",
            MazeSymbol.Wall => "███",
            MazeSymbol.Path => "[-]",
            _ => "   "
        };
    }
}
