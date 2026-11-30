namespace Graphs.UniObuda.Alga;

using Common.UniObuda.Alga;
using System;
using System.Collections.Generic;

public class Program
{

    public static void Main(string[] args)
    {
        AppDecorator.Header("Map Demo - Graph of Cities");

        Graph<City> graph = new Graph<City>();

        GraphNode<City> budapest = new GraphNode<City>(new City("Budapest", 1750000, false));
        GraphNode<City> vienna = new GraphNode<City>(new City("Bécs", 1880000, false));
        GraphNode<City> bratislava = new GraphNode<City>(new City("Pozsony", 430000, false));
        GraphNode<City> miskolc = new GraphNode<City>(new City("Miskolc", 165000, false));
        GraphNode<City> kosice = new GraphNode<City>(new City("Kassa", 245000, false));
        GraphNode<City> krakow = new GraphNode<City>(new City("Krakkó", 760000, false));
        GraphNode<City> warsaw = new GraphNode<City>(new City("Varsó", 1790000, true));

        graph.AddNode(budapest);
        graph.AddNode(vienna);
        graph.AddNode(bratislava);
        graph.AddNode(miskolc);
        graph.AddNode(kosice);
        graph.AddNode(krakow);
        graph.AddNode(warsaw);

        graph.AddUndirectedEdge(budapest, miskolc);
        graph.AddUndirectedEdge(budapest, vienna);
        graph.AddUndirectedEdge(budapest, bratislava);

        graph.AddUndirectedEdge(miskolc, kosice);
        graph.AddUndirectedEdge(kosice, krakow);
        graph.AddUndirectedEdge(krakow, warsaw);

        Console.WriteLine("\nBreadthFirstSearch from Budapest:");
        graph.BreadthFirstSearch(budapest, node =>
        {
            Console.WriteLine($"- Visited city: {node.Data.Name}");
        });

        Console.WriteLine("\nBreadthFirstSearch from Budapest with distances:");
        graph.BreadthFirstSearch(budapest, (node, distance) =>
        {
            string indent = new string(' ', distance * 2);
            Console.WriteLine($"{indent}- Visited city: {node.Data.Name} (Distance: {distance})");
        });

        Console.WriteLine("\nDepthFirstSearch from Budapest:");
        graph.DepthFirstSearch(budapest, node =>
        {
            Console.WriteLine($"- Visited city: {node.Data.Name}");
        });

        Console.WriteLine("\nDepthFirstSearchRec from Budapest:");
        graph.DepthFirstSearchRec(budapest, node =>
        {
            Console.WriteLine($"- Visited city: {node.Data.Name}");
        });

        Console.WriteLine("\nDepthFirstSearchRec from Budapest with depths:");
        graph.DepthFirstSearchRec(budapest, (node, depth) =>
        {
            string indent = new string('-', depth * 3);
            Console.WriteLine($"{indent}> Visited city: {node.Data.Name} (Depth: {depth})");
        });

        Console.WriteLine("\n--- Veszélyeztetett lakosság számítása (Max 2 ugrás) ---");
        int totalPopulationAtRisk = 0;
        graph.BreadthFirstSearch(budapest, (node, distance) =>
        {
            if (distance <= 2)
            {
                totalPopulationAtRisk += node.Data.Population;
                Console.WriteLine($"[Nap {distance}] {node.Data.Name} fertőzött! (+{node.Data.Population} fő)");
            }
        });
        Console.WriteLine($"Összesen {totalPopulationAtRisk} ember van veszélyben 2 nap alatt.");



        Console.WriteLine("\n--- Find Antidote from Budapest (DFS) ---");
        bool metroFound = false;
        graph.DepthFirstSearchRec(budapest, (node, depth) =>
        {
            if (!metroFound )
            {
                Console.WriteLine($"[Search...] Travelling: {node.Data.Name}");

                if (node.Data.HasAntidote)
                {
                    Console.WriteLine($"Antidote found: {node.Data.Name}!");
                    Console.WriteLine($"Need to travel through {depth} cities to get antidote from Budapest");
                    metroFound = true;
                }
            }
        });

    }

}
