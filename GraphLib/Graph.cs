namespace GraphLib
{
    public class Graph
    {

        // key - id, value - список рёбер из вершины
        private Dictionary<int, List<Edge>> _adjacencyList;

        private Dictionary<int, Node> _nodes;
        // key - id, value - список узлов входящих в этот узел
        private Dictionary<int, HashSet<int>> _incomingEdges;

        public bool IsDirected { get; private set; }

        public int NodeCount => _nodes.Count;

        public int EdgeCount { get; private set; }

        public IEnumerable<Node> Nodes => _nodes.Values;

        public Graph(bool isDirected = false)
        {
            _adjacencyList = new Dictionary<int, List<Edge>>();
            _incomingEdges = new Dictionary<int, HashSet<int>>();
            _nodes = new Dictionary<int, Node>();
            IsDirected = isDirected;
            EdgeCount = 0;
        }


        public void AddNode(Node node)
        {
            if (!_nodes.ContainsKey(node.Id))
            {
                _nodes[node.Id] = node;
                _adjacencyList[node.Id] = new List<Edge>();
                _incomingEdges[node.Id] = new HashSet<int>();
            }
        }

        public bool RemoveNode(int nodeId)
        {
            if (!_nodes.ContainsKey(nodeId))
                return false;

            foreach (int fromId in _incomingEdges[nodeId])
            {
                _adjacencyList[fromId].RemoveAll(e => e.To == nodeId);
                EdgeCount--;
            }

            EdgeCount -= _adjacencyList[nodeId].Count;
            _adjacencyList.Remove(nodeId);
            _incomingEdges.Remove(nodeId);
            _nodes.Remove(nodeId);

            return true;
        }

        public void AddEdge(int from, int to, int weight = 1)
        {

            if (!_nodes.ContainsKey(from))
                AddNode(new Node(from));

            if (!_nodes.ContainsKey(to))
                AddNode(new Node(to));

            _adjacencyList[from].Add(new Edge(from, to, weight));
            _incomingEdges[to].Add(from);
            EdgeCount++;

            if (!IsDirected)
            {
                _adjacencyList[to].Add(new Edge(to, from, weight));
                EdgeCount++;
            }
        }

        public bool RemoveEdge(int from, int to)
        {
            if (!_adjacencyList.ContainsKey(from))
                return false;

            bool removed = _adjacencyList[from].RemoveAll(e => e.To == to) > 0;

            if (removed)
            {
                _incomingEdges[to].Remove(from);
                EdgeCount--;

                if (!IsDirected && _adjacencyList.ContainsKey(to))
                {
                    _adjacencyList[to].RemoveAll(e => e.To == from);
                    _incomingEdges[from].Remove(to);
                    EdgeCount--;
                }
            }

            return removed;
        }

        public IEnumerable<Edge> GetEdges(int nodeId)
        {
            return _adjacencyList.ContainsKey(nodeId)
                ? _adjacencyList[nodeId]
                : Enumerable.Empty<Edge>();
        }

        public IEnumerable<int> GetNeighbors(int nodeId)
        {
            return GetEdges(nodeId).Select(e => e.To);
        }

        public double? GetEdgeWeight(int from, int to)
        {
            if (!_adjacencyList.ContainsKey(from))
                return null;

            var edge = _adjacencyList[from].FirstOrDefault(e => e.To == to);
            return edge?.Weight;
        }

        public bool HasEdge(int from, int to)
        {
            return _adjacencyList.ContainsKey(from) &&
                    _adjacencyList[from].Any(e => e.To == to);
        }

        public bool HasNode(int nodeId)
        {
            return _nodes.ContainsKey(nodeId);
        }

        public Node GetNode(int nodeId)
        {
            return _nodes.ContainsKey(nodeId) ? _nodes[nodeId] : null;
        }

        public IEnumerable<Edge> GetAllEdges()
        {
            var edges = new List<Edge>();

            foreach (var nodeEdges in _adjacencyList.Values)
            {
                edges.AddRange(nodeEdges);
            }

            return edges;
        }
        public void Clear()
        {
            _adjacencyList.Clear();
            _incomingEdges.Clear();
            _nodes.Clear();
            EdgeCount = 0;
        }
    }
}

