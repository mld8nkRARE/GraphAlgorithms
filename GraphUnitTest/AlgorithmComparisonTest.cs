using GraphLib;
using BreadthFirstSearchAlg;
using DijkstraAlg;
using PrimAlg;
namespace GraphUnitTest
{
    [TestClass]
    public class AlgorithmComparisonTest
    {
        [TestMethod]
        public void Dijkstra_WithUnitWeights_EqualsBfs_Distances()
        {
            //граф с единичными весами
            var g = new Graph(isDirected: false);
            g.AddEdge(1, 2, 1);
            g.AddEdge(1, 3, 1);
            g.AddEdge(2, 4, 1);
            g.AddEdge(3, 4, 1);

            var (dijkstraDist, _) = Dijkstra.FindShortestPaths(g, 1);
            var (bfsDist, _) = BreadthFirstSearch.FindShortestPaths(g, 1);

            foreach (var nodeId in g.Nodes.Select(n => n.Id))
            {
                var d = dijkstraDist[nodeId];
                var b = bfsDist[nodeId];

                if (double.IsPositiveInfinity(d))
                    Assert.AreEqual(-1, b);
                else
                    Assert.AreEqual((int)d, b);
            }
        }

        [TestMethod]
        public void Prim_OnCompleteGraph_MinWeightIsPredictable()
        {
            var g = new Graph(isDirected: false);

            g.AddEdge(1, 2, 10);
            g.AddEdge(1, 3, 20);
            g.AddEdge(1, 4, 30);
            g.AddEdge(2, 3, 15);
            g.AddEdge(2, 4, 25);
            g.AddEdge(3, 4, 5);

            var mst = Prim.FindMinimumSpanningTree(g, 1);
            var totalWeight = mst.Sum(e => e.Weight);

            //(3-4:5), (1-2:10), (2-3:15) = 30
            Assert.AreEqual(3, mst.Count);
            Assert.AreEqual(30, totalWeight);
        }


    }
}
