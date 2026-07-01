using System.Diagnostics;
using GraphLib;
using BreadthFirstSearchAlg;
using DijkstraAlg;
using PrimAlg;


class Program
{
    static void Main(string[] args)
    {
        int[] nodeCounts = { 100, 1000, 5000 }; //n
        int[] edgeCounts = { 1000, 10000, 50000 }; //m

        for (int i = 0; i < nodeCounts.Length; i++)
        {
            Run(nodeCounts[i], edgeCounts[i]);
            Console.WriteLine();
        }

        Console.ReadKey();
    }

    static void Run(int n, int m)
    {
        Console.WriteLine($"n = {n}, m = {m}");

        // Генерация графа
        var sw = Stopwatch.StartNew();
        var graph = GenerateRandomGraph(n, m);
        sw.Stop();
        Console.WriteLine($"Время генерации: {sw.ElapsedMilliseconds} мс");

        //Проверка связности (BFS)
        sw.Restart();
        var (bfsDist, parents) = BreadthFirstSearch.FindShortestPaths(graph, 0);
        sw.Stop();
        bool isConnected = bfsDist.Values.All(d => d != -1);
        Console.WriteLine($"Проверка связности: {(isConnected ? "связный" : "несвязный")}, время: {sw.ElapsedMilliseconds} мс");

        // Остовное дерево (Prim)
        sw.Restart();
        var mst = Prim.FindMinimumSpanningTree(graph, 0);
        sw.Stop();
        Console.WriteLine($"Остовное дерево: время: {sw.ElapsedMilliseconds} мс");

        //Кратчайшие пути (Dijkstra)
        sw.Restart();
        var (dist, prev) = Dijkstra.FindShortestPaths(graph, 0);
        sw.Stop();
        Console.WriteLine($"Дейкстра: время: {sw.ElapsedMilliseconds} мс");
    }
    static Graph GenerateRandomGraph(int n, int m)
    {
        var graph = new Graph(isDirected: false);
        var random = new Random();
        var addedEdges = new HashSet<(int, int)>();

        for (int i = 0; i < n; i++)
            graph.AddNode(new Node(i));

        while (graph.EdgeCount / 2 < m)
        {
            int u = random.Next(0, n);
            int v = random.Next(0, n);
            if (u == v) continue;
            int keyU = Math.Min(u, v);
            int keyV = Math.Max(u, v);

            if (addedEdges.Add((keyU, keyV)))
            {
                int weight = random.Next(1, 100);
                graph.AddEdge(u, v, weight);
            }
        }

        return graph;
    }
    public void DFS(Graph graph, int startNodeID, int targetID)
    {
        HashSet<int> visited = new HashSet<int>();
        Stack<int> path = new Stack<int>();
        DFSRecursive(graph, startNodeID, visited,targetID,path);
    }
    public bool DFSRecursive(Graph graph, int nodeID,HashSet<int> visited,int targetID,Stack<int> path)
    {
        visited.Add(nodeID);
        path.Push(nodeID);
        if (nodeID == targetID)
        {
            return true;
        }
           
        IEnumerable<int> neighbors = graph.GetNeighbors(nodeID);
        foreach (int neighbor in neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                if (DFSRecursive(graph, neighbor, visited, targetID, path))
                    return true;
            }
        }
            
        path.Pop();
        return false;
    }
}
