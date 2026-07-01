using GraphLib;
namespace BreadthFirstSearchAlg
{
    public static class BreadthFirstSearch
    {
        public static (Dictionary<int, int> Distances, Dictionary<int, int> Parent) FindShortestPaths(Graph graph, int startNodeId)
        {
            if (!graph.HasNode(startNodeId))
                throw new ArgumentException("Стартовый узел не найден в графе");
            //key - id, value - dist
            var distances = new Dictionary<int, int>();
            //key - to , value - from
            var parent = new Dictionary<int, int>();
            var visited = new HashSet<int>();
            var queue = new Queue<int>();

            foreach (var node in graph.Nodes)
            {
                distances[node.Id] = -1;
            }

            distances[startNodeId] = 0;
            queue.Enqueue(startNodeId);
            visited.Add(startNodeId);

            while (queue.Count > 0)
            {
                int u = queue.Dequeue();

                foreach (var edge in graph.GetEdges(u))
                {
                    int v = edge.To;

                    if (!visited.Contains(v))
                    {
                        distances[v] = distances[u] + 1;
                        parent[v] = u;
                        visited.Add(v);
                        queue.Enqueue(v);
                    }
                }
            }

            return (distances, parent);
        }

        public static IEnumerable<int> ReconstructPath(Dictionary<int, int> parent, int start, int target)
        {
            //нельзя дойти до таргет
            if (!parent.ContainsKey(target) && start != target)
                return Enumerable.Empty<int>();

            var path = new List<int>();

            for (int current = target; current != start; current = parent[current])
            {
                path.Add(current);
            }

            path.Add(start);
            path.Reverse();
            return path;
        }
    }
}
