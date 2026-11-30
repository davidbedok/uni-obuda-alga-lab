namespace HelloWorld.UniObuda.Alga;

using HelloWorld.UniObuda.Alga.DataStuctures;
using HelloWorld.UniObuda.Alga.Functional;
using HelloWorld.UniObuda.Alga.Generic;
using HelloWorld.UniObuda.Alga.Recursion;
using HelloWorld.UniObuda.Alga.EvolutionaryAlgorithms;
using HelloWorld.UniObuda.Alga.Backtrack;
using HelloWorld.UniObuda.Alga.Graphs;
using HelloWorld.UniObuda.Alga.Pathfinding;

public class Program
{
    public static void Main(string[] args)
    {
        // GenericDemo();
        // FunctionalDemo();
        // DataStucturesDemo();
        // RecursionDemo();
        // EvolutionDemo();
        // Backtrack();
        // Graphs();
        PathFinder();
    }

    private static void GenericDemo()
    {
        DemoGeneric.GenericSyntaxDemo();
        DemoGeneric.GenericMultiArgsDemo();
        DemoGeneric.GenericReturnTypeDemo();
        DemoGeneric.GenericJobDemo();
    }

    private static void FunctionalDemo()
    {
        DemoFunctional.CallbackWithInterfacesDemo();
        DemoFunctional.CallbackWithDelegatesDemo();
    }

    private static void DataStucturesDemo()
    {
        DemoDataStructures.HelloBrowserHistory();
    }

    private static void RecursionDemo()
    {
        DemoRecursion.CountDownDemo();
        // DemoRecursion.CalculationDemo();
        // DemoRecursion.SumDigitsDemo();
        // DemoRecursion.FactorialDemo();
        // DemoRecursion.FibonacciDemo();
        // DemoRecursion.DrawerDemo();
        // DemoRecursion.TowerOfHanoiDemo();
        // DemoRecursion.SierpinskiTriangleDemo();

    }

    private static void EvolutionDemo()
    {
        GenericAlgorithmDemo.ExecuteDemo();
    }

    private static void Backtrack()
    {
        DemoBacktrack.BackTrackRun();
    }

    private static void Graphs()
    {
        DemoGraph.MapDemo();
    }

    private static void PathFinder()
    {
        DemoPathFinder.Demo();
    }

}
