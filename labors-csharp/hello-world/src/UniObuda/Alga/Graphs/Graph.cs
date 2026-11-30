namespace HelloWorld.UniObuda.Alga.Graphs;

using System;
using System.Linq;
using System.Collections.Generic;

public class Graph<T>
{

    private readonly List<GraphNode<T>> nodes;

    public IReadOnlyList<GraphNode<T>> Nodes { 
        get { return this.nodes.AsReadOnly(); }
    }

    public Graph()
    {
        this.nodes = new List<GraphNode<T>>();
    }

    public void AddNode(GraphNode<T> node)
    {
        this.nodes.Add(node);
    }

    public void AddUndirectedEdge(GraphNode<T> nodeA, GraphNode<T> nodeB)
    {
        nodeA.AddNeighbor(nodeB);
        nodeB.AddNeighbor(nodeA);
    }

    public void AddDirectedEdge(GraphNode<T> from, GraphNode<T> to)
    {
        from.AddNeighbor(to);
    }

    public void BreadthFirstSearch(GraphNode<T> startNode, Action<GraphNode<T>> action)
    {
        if (startNode == null || !this.nodes.Contains(startNode)) {
            return;
        }

        HashSet<GraphNode<T>> visited = new HashSet<GraphNode<T>>();
        Queue<GraphNode<T>> queue = new Queue<GraphNode<T>>();

        visited.Add(startNode);
        queue.Enqueue(startNode);

        while (queue.Count > 0)
        {
            GraphNode<T> currentNode = queue.Dequeue();
            action(currentNode);

            foreach (GraphNode<T> neighbor in currentNode.Neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    public void BreadthFirstSearch(GraphNode<T> startNode, Action<GraphNode<T>, int> action)
    {
        if (startNode == null || !this.nodes.Contains(startNode)) {
            return;
        }

        Dictionary<GraphNode<T>, int> distances = new Dictionary<GraphNode<T>, int>();
        Queue<GraphNode<T>> queue = new Queue<GraphNode<T>>();

        distances.Add(startNode, 0);
        queue.Enqueue(startNode);

        while (queue.Count > 0)
        {
            GraphNode<T> currentNode = queue.Dequeue();
            
            int currentDistance = distances[currentNode];
            action(currentNode, currentDistance);

            foreach (GraphNode<T> neighbor in currentNode.Neighbors)
            {
                if (!distances.ContainsKey(neighbor))
                {
                    distances.Add(neighbor, currentDistance + 1);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    public void DepthFirstSearch(GraphNode<T> startNode, Action<GraphNode<T>> action)
    {
        if (startNode == null || !this.nodes.Contains(startNode)) {
            return;
        }

        HashSet<GraphNode<T>> visited = new HashSet<GraphNode<T>>();
        Stack<GraphNode<T>> stack = new Stack<GraphNode<T>>();

        visited.Add(startNode);
        stack.Push(startNode);

        while (stack.Count > 0)
        {
            GraphNode<T> currentNode = stack.Pop();
            action(currentNode);

            // LINQ version
            /*
            foreach (GraphNode<T> neighbor in currentNode.Neighbors.AsEnumerable().Reverse())
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    stack.Push(neighbor);
                }
            }
            */

            for (int i = currentNode.Neighbors.Count - 1; i >= 0; i--)
            {
                GraphNode<T> neighbor = currentNode.Neighbors[i];
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    stack.Push(neighbor);
                }
            }
        }
    }

    public void DepthFirstSearchRec(GraphNode<T> startNode, Action<GraphNode<T>> action)
    {
        if (startNode == null || !this.nodes.Contains(startNode))
            return;

        HashSet<GraphNode<T>> visited = new HashSet<GraphNode<T>>();
        DepthFirstSearchRec(startNode, visited, action);
    }

    private void DepthFirstSearchRec(GraphNode<T> currentNode, HashSet<GraphNode<T>> visited, Action<GraphNode<T>> action)
    {
        visited.Add(currentNode);
        action(currentNode);
        foreach (GraphNode<T> neighbor in currentNode.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                DepthFirstSearchRec(neighbor, visited, action);
            }
        }
    }

    public void DepthFirstSearchRec(GraphNode<T> startNode, Action<GraphNode<T>, int> action)
    {
        if (startNode == null || !this.nodes.Contains(startNode))
        {
            return;
        }
        HashSet<GraphNode<T>> visited = new HashSet<GraphNode<T>>();
        DepthFirstSearchRec(startNode, visited, action, 0);
    }

    private void DepthFirstSearchRec(GraphNode<T> currentNode, HashSet<GraphNode<T>> visited, Action<GraphNode<T>, int> action, int depth)
    {
        visited.Add(currentNode);
        action(currentNode, depth);
        foreach (GraphNode<T> neighbor in currentNode.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                DepthFirstSearchRec(neighbor, visited, action, depth + 1);
            }
        }
    }

}