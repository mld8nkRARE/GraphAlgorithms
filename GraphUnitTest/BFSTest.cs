using GraphLib;
using BreadthFirstSearchAlg;
namespace GraphUnitTest
{
    [TestClass]
    public class BFSTest
    {
        [TestMethod]
        public void FindShortestPaths_SimpleGraph_ReturnsCorrectDistances()
        {
            var g = new Graph(isDirected: false);
            g.AddEdge(1, 2); // A-B
            g.AddEdge(1, 3); // A-C
            g.AddEdge(2, 3); // B-C
            g.AddEdge(2, 4); // B-D

            var (distances, parent) = BreadthFirstSearch.FindShortestPaths(g, 1);

            Assert.AreEqual(0, distances[1]);
            Assert.AreEqual(1, distances[2]);
            Assert.AreEqual(1, distances[3]);
            Assert.AreEqual(2, distances[4]);

            var path = BreadthFirstSearch.ReconstructPath(parent, 1, 4);
            var pathList = path.ToList();
            Assert.AreEqual(3, pathList.Count);
            Assert.AreEqual(1, pathList.First());
            Assert.AreEqual(4, pathList.Last());
        }

        [TestMethod]
        public void FindShortestPaths_DisconnectedGraph_UnreachableNodesHaveMinusOne()
        {
            var g = new Graph(isDirected: false);
            g.AddEdge(1, 2);
            g.AddEdge(3, 4);

            var (distances, par) = BreadthFirstSearch.FindShortestPaths(g, 1);

            Assert.AreEqual(0, distances[1]);
            Assert.AreEqual(1, distances[2]);
            Assert.AreEqual(-1, distances[3]); // недостижим
            Assert.AreEqual(-1, distances[4]);
        }

        [TestMethod]
        public void FindShortestPaths_SingleNode_ReturnsZero()
        {
            var g = new Graph(isDirected: false);
            g.AddNode(new Node(42));

            var (distances, par) = BreadthFirstSearch.FindShortestPaths(g, 42);

            Assert.AreEqual(0, distances[42]);
        }

        [TestMethod]
        public void FindShortestPaths_InvalidStartNode_ThrowsException()
        {
            var g = new Graph(isDirected: false);
            g.AddNode(new Node(1));

            Assert.ThrowsException<ArgumentException>(() =>
                BreadthFirstSearch.FindShortestPaths(g, 999));
        }

        [TestMethod]
        public void ReconstructPath_NoPath_ReturnsEmpty()
        {
            var g = new Graph(isDirected: false);
            g.AddEdge(1, 2);
            g.AddEdge(3, 4);

            var (dist, parent) = BreadthFirstSearch.FindShortestPaths(g, 1);

            var path = BreadthFirstSearch.ReconstructPath(parent, 1, 4);

            Assert.IsFalse(path.Any());
        }



        [TestMethod]
        public void FindShortestPaths_DirectedGraph_RespectsEdgeDirection()
        {
            // 1 → 2 → 3
            var g = new Graph(isDirected: true);
            g.AddEdge(1, 2);
            g.AddEdge(2, 3);

            var (distances, _) = BreadthFirstSearch.FindShortestPaths(g, 1);

            Assert.AreEqual(0, distances[1]);
            Assert.AreEqual(1, distances[2]);
            Assert.AreEqual(2, distances[3]);

            var (distancesBack, _) = BreadthFirstSearch.FindShortestPaths(g, 3);

            Assert.AreEqual(0, distancesBack[3]);
            Assert.AreEqual(-1, distancesBack[2]);
            Assert.AreEqual(-1, distancesBack[1]);
        }
    }
}
