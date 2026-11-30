namespace HelloWorld.UniObuda.Alga.Graphs;

using System;
using System.Collections.Generic;

public class GraphNode<T>
{

    private readonly T data;

    private readonly List<GraphNode<T>> neighbors = new List<GraphNode<T>>();

    public T Data { 
        get { return this.data; }
    }

    public IReadOnlyList<GraphNode<T>> Neighbors { 
        get { return this.neighbors.AsReadOnly(); }
    }

    public GraphNode(T data)
    {
        this.data = data;
        this.neighbors = new List<GraphNode<T>>();
    }

    public void AddNeighbor(GraphNode<T> neighbor)
    {
        if (!this.neighbors.Contains(neighbor))
        {
            this.neighbors.Add(neighbor);
        }
    }

    public override string ToString()
    {
        return this.data!.ToString()!;
    }

}