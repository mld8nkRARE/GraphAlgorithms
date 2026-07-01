using GraphLib;
namespace DijkstraAlg
{
    public static class Dijkstra
    {
        public static (Dictionary<int, int> Distances, Dictionary<int, int> Previous) FindShortestPaths(Graph graph, int startNodeId)
        {
            if (!graph.HasNode(startNodeId))
                throw new ArgumentException("Стартовый узел не найден в графе");
            //key - id, value - min dist
            var distances = new Dictionary<int, int>();
            //key - to, value - from
            var previous = new Dictionary<int, int>();
            var visited = new HashSet<int>();


            foreach (var node in graph.Nodes)
            {
                distances[node.Id] = int.MaxValue;
            }
            distances[startNodeId] = 0;

            while (visited.Count < graph.NodeCount)
            {
                //непосещённый узел с минимальным расстоянием
                int? u = null;
                int minDist = int.MaxValue;

                foreach (var node in graph.Nodes)
                {
                    if (!visited.Contains(node.Id) && distances[node.Id] < minDist)
                    {
                        minDist = distances[node.Id];
                        u = node.Id;
                    }
                }

                if (u == null || minDist == int.MaxValue)
                    break;

                //смотрим куда идут ребра из ноды
                foreach (var edge in graph.GetEdges(u.Value))
                {
                    int v = edge.To;
                    int newDist = distances[u.Value] + edge.Weight;

                    if (newDist < distances[v])
                    {
                        distances[v] = newDist;
                        previous[v] = u.Value;
                    }
                }
                visited.Add(u.Value);
            }

            return (distances, previous);
        }

        public static IEnumerable<int> ReconstructPath(Dictionary<int, int> previous, int start, int target)
        {
            var path = new List<int>();

            for (int current = target; current != start; current = previous[current])
            {
                if (!previous.ContainsKey(current))
                    return Enumerable.Empty<int>();

                path.Add(current);
            }

            path.Add(start);
            path.Reverse();
            return path;
        }
        public static Dictionary<int, List<int>> AllPathDictionary(IEnumerable<int> allNodes, int start, Dictionary<int, int> previous)
        {
            var allPaths = new Dictionary<int, List<int>>();
            foreach (var node in allNodes)
            {
                if (node == start)
                {
                    allPaths[node] = new List<int> { start };
                    continue;
                }
                try
                {
                    var path = ReconstructPath(previous, start, node);
                    allPaths[node] = path.ToList();
                }
                catch
                {
                }
            }
            return allPaths;
        }
    }
}
