using GraphLib;
using PrimAlg;

namespace GraphUnitTest
{
    [TestClass]
    public class PrimTest
    {
        [TestMethod]
        public void FindMinimumSpanningTree_ReturnsCorrectEdges()
        {
            var g = new Graph (isDirected: false);
            g.AddEdge(1, 2, 2); // A-B
            g.AddEdge(2, 3, 3); // B-C
            g.AddEdge(1, 3, 4); // A-C
            g.AddEdge(3, 4, 1); // C-D
            g.AddEdge(2, 4, 5); // B-D

            var mst = Prim.FindMinimumSpanningTree(g, 1);

            Assert.AreEqual(3, mst.Count);

            var totalWeight = mst.Sum(e => e.Weight);
            Assert.AreEqual(6, totalWeight);

            // все вершины есть в рёбрах
            var allNodesInMst = new HashSet<int>();
            foreach (var e in mst)
            {
                allNodesInMst.Add(e.From);
                allNodesInMst.Add(e.To);
            }
            Assert.AreEqual(4, allNodesInMst.Count);
        }

        [TestMethod]
        public void FindMinimumSpanningTree_DirectedGraph_ThrowsException()
        {
            var g = new Graph(isDirected: true);
            g.AddEdge(1, 2, 5);

            Assert.ThrowsException<InvalidOperationException>(() =>
                Prim.FindMinimumSpanningTree(g, 1));
        }

        [TestMethod]
        public void FindMinimumSpanningTree_SingleNode_ReturnsEmptyList()
        {
            var g = new Graph(isDirected: false);
            g.AddNode(new Node(42));

            var mst = Prim.FindMinimumSpanningTree(g, 42);

            Assert.AreEqual(0, mst.Count);
        }

        [TestMethod]
        public void FindMinimumSpanningTree_DisconnectedGraph_ReturnsPartialMst()
        {
            var g = new Graph(isDirected: false);
            g.AddEdge(1, 2, 1);
            g.AddEdge(3, 4, 2);

            var mst = Prim.FindMinimumSpanningTree(g, 1);

            Assert.AreEqual(1, mst.Count);
            Assert.AreEqual(1, mst[0].Weight);

            var edgeNodes = new[] { mst[0].From, mst[0].To };
            Assert.IsTrue(edgeNodes.Contains(1));
            Assert.IsTrue(edgeNodes.Contains(2));
        }

        [TestMethod]
        public void FindMinimumSpanningTree_AllEdgesSameWeight_ReturnValidMst()
        {
            var g = new Graph(isDirected: false);
            g.AddEdge(1, 2, 1);
            g.AddEdge(1, 3, 1);
            g.AddEdge(2, 3, 1);

            var mst = Prim.FindMinimumSpanningTree(g, 1);

            Assert.AreEqual(2, mst.Count);
            Assert.AreEqual(2, mst.Sum(e => e.Weight));
        }

        [TestMethod]
        public void FindMinimumSpanningTree_InvalidStartNode_ThrowsException()
        {
            var g = new Graph(isDirected: false);
            g.AddNode(new Node(1));

            Assert.ThrowsException<ArgumentException>(() =>
                Prim.FindMinimumSpanningTree(g, 999));
        }
    }
}
