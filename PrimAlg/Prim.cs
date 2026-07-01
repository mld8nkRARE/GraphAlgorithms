using GraphLib;
namespace PrimAlg
{
    public static class Prim
    {

        public static List<Edge> FindMinimumSpanningTree(Graph graph, int startNodeId)
        {
            if (!graph.HasNode(startNodeId))
                throw new ArgumentException("Стартовый узел не найден в графе");

            if (graph.IsDirected)
                throw new InvalidOperationException("Нужен неориентированный граф");

            //минимальный вес ребра
            var key = new Dictionary<int, int>();

            var parent = new Dictionary<int, int>();
            var nodeInMST = new HashSet<int>();

            foreach (var node in graph.Nodes)
            {
                key[node.Id] = int.MaxValue;
            }
            key[startNodeId] = 0;

            while (nodeInMST.Count < graph.NodeCount)
            {
                //ищем мин вершину 
                int? u = null;
                int minKey = int.MaxValue;

                foreach (var node in graph.Nodes)
                {
                    if (!nodeInMST.Contains(node.Id) && key[node.Id] < minKey)
                    {
                        minKey = key[node.Id];
                        u = node.Id;
                    }
                }

                if (u == null || minKey == int.MaxValue)
                    break;

                foreach (var edge in graph.GetEdges(u.Value))
                {
                    int v = edge.To;
                    int weight = edge.Weight;

                    if (!nodeInMST.Contains(v) && weight < key[v])
                    {
                        key[v] = weight;
                        parent[v] = u.Value;
                    }
                }
                nodeInMST.Add(u.Value);
            }

            // 3. Собираем итоговое дерево: преобразуем parent → список рёбер
            var mstEdges = new List<Edge>();
            foreach (var node in parent)
            {
                int child = node.Key;
                int from = node.Value;
                int weight = key[child];  // вес ребра, которым подключили child

                mstEdges.Add(new Edge(from, child, weight));
            }

            return mstEdges;
        }
    }
}
