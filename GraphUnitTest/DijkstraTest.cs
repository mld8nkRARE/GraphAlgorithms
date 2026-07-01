using GraphLib;
using DijkstraAlg;
namespace GraphUnitTest
{
    [TestClass]
    public class DijkstraTest
    {
        [TestMethod]
        public void FindShortestPaths_SimpleGraph_ReturnsCorrectDistances()
        {
            // 1 --(4)--> 2, 1 --(2)--> 3, 3 --(1)--> 2
            var g = new Graph(isDirected: true);
            g.AddEdge(1, 2, 4);
            g.AddEdge(1, 3, 2);
            g.AddEdge(3, 2, 1);

            var (distances, previous) = Dijkstra.FindShortestPaths(g, 1);

            Assert.AreEqual(0, distances[1]);
            Assert.AreEqual(3, distances[2]);
            Assert.AreEqual(2, distances[3]);

            var path = Dijkstra.ReconstructPath(previous, 1, 2);
            CollectionAssert.AreEqual(new[] { 1, 3, 2 }, path.ToList());
        }

        [TestMethod]
        public void FindShortestPaths_DisconnectedGraph_UnreachableNodesHaveInfinity()
        {
            var g = new Graph(isDirected: true);
            g.AddEdge(1, 2, 5);
            g.AddEdge(3, 4, 10);

            var (distances, prev) = Dijkstra.FindShortestPaths(g, 1);

            Assert.AreEqual(0, distances[1]);
            Assert.AreEqual(5, distances[2]);
            Assert.AreEqual(int.MaxValue, distances[3]); // недостижим
            Assert.AreEqual(int.MaxValue, distances[4]);
        }

        [TestMethod]
        public void FindShortestPaths_SingleNode_ReturnsZero()
        {
            var g = new Graph(isDirected: true);

            g.AddNode(new Node(42));

            var (distances, prev) = Dijkstra.FindShortestPaths(g, 42);

            Assert.AreEqual(0, distances[42]);
        }

        [TestMethod]
        public void FindShortestPaths_InvalidStartNode_ThrowsException()
        {
            var g = new Graph(isDirected: true);
            g.AddNode(new Node(1));

            Assert.ThrowsException<ArgumentException>(() =>
                Dijkstra.FindShortestPaths(g, 999));
        }

        [TestMethod]
        public void ReconstructPath_NoPath_ReturnsEmpty()
        {
            var g = new Graph(isDirected: true);
            g.AddEdge(1, 2, 1);
            g.AddEdge(3, 4, 1);

            var (dist, previous) = Dijkstra.FindShortestPaths(g, 1);

            var path = Dijkstra.ReconstructPath(previous, 1, 4);

            Assert.IsFalse(path.Any());
        }

        [TestMethod]
        public void FindShortestPaths_WithZeroWeightEdges()
        {
            var g = new Graph(isDirected: true);
            g.AddEdge(1, 2, 0);
            g.AddEdge(2, 3, 5);

            var (distances, previous) = Dijkstra.FindShortestPaths(g, 1);

            Assert.AreEqual(0, distances[1]);
            Assert.AreEqual(0, distances[2]);
            Assert.AreEqual(5, distances[3]);

            var path = Dijkstra.ReconstructPath(previous, 1, 3);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, path.ToList());
        }
    }
}

   