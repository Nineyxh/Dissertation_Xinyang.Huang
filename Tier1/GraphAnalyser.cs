using System;
using System.Collections.Generic;
using System.Linq;
using PCGEngine.Tier2;

namespace PCGEngine.Tier1
{
    public struct AnalysisResult
    {
        public int    NodeCount;
        public int    EdgeCount;
        public double BranchingFactor;
        public int    CycleCount;
        public int    CriticalPathLength;
        public double SpatialUtilization;
    }

    public class GraphAnalyser
    {
        public AnalysisResult Analyse(MissionGraph graph, MissionNode start, MissionNode goal,
                                      VoxelGrid voxelGrid)
        {
            return new AnalysisResult
            {
                NodeCount          = graph.Nodes.Count,
                EdgeCount          = graph.Edges.Count,
                BranchingFactor    = CalculateBranchingFactor(graph),
                CycleCount         = CountCyclesViaDFS(graph),
                CriticalPathLength = GetShortestPathLength(graph, start, goal),
                SpatialUtilization = CalculateSpatialUtilization(voxelGrid),
            };
        }

        private double CalculateBranchingFactor(MissionGraph graph)
        {
            var nonGoalNodes = graph.Nodes.Where(n => n.Type != NodeType.Goal).ToList();
            if (nonGoalNodes.Count == 0) return 0.0;
            int outDegreeSum = graph.Edges.Count(e => nonGoalNodes.Contains(e.FromNode));
            return (double)outDegreeSum / nonGoalNodes.Count;
        }

        private int CountCyclesViaDFS(MissionGraph graph)
        {
            var color     = new Dictionary<MissionNode, int>();
            int backEdges = 0;

            var dfsStack = new Stack<(MissionNode node, MissionNode? parent)>();

            foreach (var root in graph.Nodes)
            {
                if (color.GetValueOrDefault(root) != 0) continue;
                dfsStack.Push((root, null));

                while (dfsStack.Count > 0)
                {
                    var (node, parent) = dfsStack.Pop();

                    if (color.GetValueOrDefault(node) == 0)
                    {
                        color[node] = 1;
                        dfsStack.Push((node, parent));

                        foreach (var edge in graph.Edges.Where(e => e.FromNode == node))
                        {
                            int nc = color.GetValueOrDefault(edge.ToNode);
                            if (nc == 0)
                                dfsStack.Push((edge.ToNode, node));
                            else if (nc == 1)
                                backEdges++;
                        }
                    }
                    else
                    {
                        color[node] = 2;
                    }
                }
            }

            return backEdges;
        }

        private int GetShortestPathLength(MissionGraph graph, MissionNode start, MissionNode goal)
        {
            var queue   = new Queue<(MissionNode node, int depth)>();
            var visited = new HashSet<MissionNode>();

            queue.Enqueue((start, 1));
            visited.Add(start);

            while (queue.Count > 0)
            {
                var (node, depth) = queue.Dequeue();
                if (node == goal) return depth;

                foreach (var edge in graph.Edges.Where(e => e.FromNode == node))
                {
                    if (!visited.Contains(edge.ToNode))
                    {
                        visited.Add(edge.ToNode);
                        queue.Enqueue((edge.ToNode, depth + 1));
                    }
                }
            }
            return -1;
        }

        private double CalculateSpatialUtilization(VoxelGrid grid)
        {
            var voxels = grid.GetAllOccupiedVoxels();
            if (voxels.Count == 0) return 0.0;

            int minX = int.MaxValue, maxX = int.MinValue;
            int minY = int.MaxValue, maxY = int.MinValue;
            int minZ = int.MaxValue, maxZ = int.MinValue;

            foreach (var pos in voxels.Keys)
            {
                if (pos.X < minX) minX = pos.X; if (pos.X > maxX) maxX = pos.X;
                if (pos.Y < minY) minY = pos.Y; if (pos.Y > maxY) maxY = pos.Y;
                if (pos.Z < minZ) minZ = pos.Z; if (pos.Z > maxZ) maxZ = pos.Z;
            }

            long volume = (long)(maxX - minX + 1) * (maxY - minY + 1) * (maxZ - minZ + 1);
            return volume > 0 ? (double)voxels.Count / volume : 1.0;
        }
    }
}
