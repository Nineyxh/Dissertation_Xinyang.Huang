using System;
using System.Linq;
using PCGEngine.Tier2;

namespace PCGEngine.Tier1
{
    public class GraphTester
    {
        public static void RunTest()
        {
            Console.WriteLine("=== Tier 1: Complex Graph Generation ===");
            MissionGraph myGraph = new MissionGraph();
            MissionNode startNode = new MissionNode("Start", NodeType.Start);
            MissionNode goalNode = new MissionNode("Goal", NodeType.Goal);
            myGraph.AddNode(startNode);
            myGraph.AddNode(goalNode);
            myGraph.AddEdge(startNode, goalNode);

            GrammarRewriter rewriter = new GrammarRewriter();
            Random rand = new Random(42); 

            int targetComplexity = 15; 
            int currentStep = 0;

            while (currentStep < targetComplexity)
            {
                var availableEdges = myGraph.Edges.ToList();
                if (availableEdges.Count == 0) break;

                var edgeToBreak = availableEdges[rand.Next(availableEdges.Count)];
                ElementType randomSeal = (ElementType)rand.Next(1, 6);

                if (rewriter.ApplyLockKeyRule(myGraph, edgeToBreak.FromNode, edgeToBreak.ToNode, randomSeal))
                {
                    currentStep++;
                }
            }

            Console.WriteLine($"[Generator] Generated Complex Graph with {myGraph.Nodes.Count} nodes!");


            GraphValidator validator = new GraphValidator();
            List<string> finalPath;
            bool isSolvable = validator.IsGraphSolvable(myGraph, startNode, goalNode, out finalPath);
            if (isSolvable)
            {
                Console.WriteLine("[Validator] Complex Graph is 100% SOLVABLE.");
            }


            Console.WriteLine("\n==============================================");
            Console.WriteLine("=== Tier 2: 3D Spatial Voxel Mapping Test ===");
            Console.WriteLine("==============================================");
            
            PCGEngine.Tier2.SpatialLayoutEngine layoutEngine = new PCGEngine.Tier2.SpatialLayoutEngine();
            PCGEngine.Tier2.VoxelGrid voxelGrid = layoutEngine.GenerateLayout(myGraph, startNode);

            Console.WriteLine($"\n[Result] Total {voxelGrid.GetAllOccupiedVoxels().Count} nodes successfully mapped into 3D space!");
        }


        private static void PrintGraph(MissionGraph graph)
        {
            Console.WriteLine("--- Nodes ---");
            foreach (var node in graph.Nodes)
            {
                Console.WriteLine($"ID: {node.NodeID,-15} | Type: {node.Type,-10} | Element: {node.AssociatedElement}");
            }

            Console.WriteLine("--- Edges ---");
            foreach (var edge in graph.Edges)
            {
                Console.WriteLine($"{edge.FromNode.NodeID} ---> {edge.ToNode.NodeID}");
            }
        }
    }
}