using System;
using System.Collections.Generic;
using PCGEngine.Tier1;

namespace PCGEngine.Tier2
{
    public class SpatialLayoutEngine
    {
        private static readonly Vector3Int[] Directions =
        {
            new Vector3Int( 1,  0,  0),
            new Vector3Int(-1,  0,  0),
            new Vector3Int( 0,  0,  1),
            new Vector3Int( 0,  0, -1),
            new Vector3Int( 0,  1,  0),
            new Vector3Int( 0, -1,  0),
        };

        public VoxelGrid GenerateLayout(MissionGraph graph, MissionNode startNode, bool verbose = true, int maxRadius = 0)
        {
            int effectiveRadius = maxRadius > 0 ? maxRadius : Math.Max(10, graph.Nodes.Count * 2);
            var grid        = new VoxelGrid();
            var mappedNodes = new Dictionary<MissionNode, Vector3Int>();
            var queue       = new Queue<MissionNode>();

            if (verbose)
                Console.WriteLine("\n[Tier 2] Starting Spatial Mapping...");

            var startPos = new Vector3Int(0, 0, 0);
            grid.TryPlaceNode(startNode, startPos);
            mappedNodes[startNode] = startPos;
            queue.Enqueue(startNode);

            if (verbose)
                Console.WriteLine($"Placed {startNode.NodeID} at {startPos}");

            while (queue.Count > 0)
            {
                var current    = queue.Dequeue();
                var currentPos = mappedNodes[current];

                foreach (var neighbor in GetOutNeighbors(graph, current))
                {
                    if (mappedNodes.ContainsKey(neighbor)) continue;

                    var emptyPos = FindEmptyVoxelNear(grid, currentPos, effectiveRadius);
                    if (emptyPos.HasValue)
                    {
                        grid.TryPlaceNode(neighbor, emptyPos.Value);
                        mappedNodes[neighbor] = emptyPos.Value;
                        queue.Enqueue(neighbor);
                        if (verbose)
                            Console.WriteLine($"Placed {neighbor.NodeID,-18} at {emptyPos.Value}");
                    }
                    else
                    {
                        if (verbose)
                            Console.WriteLine($"[WARNING] No empty voxel found for {neighbor.NodeID}.");
                    }
                }
            }

            if (verbose)
                Console.WriteLine($"[Tier 2] Mapping complete. {grid.GetAllOccupiedVoxels().Count} nodes placed.");

            return grid;
        }

        private List<MissionNode> GetOutNeighbors(MissionGraph graph, MissionNode node)
        {
            var result = new List<MissionNode>();
            foreach (var edge in graph.Edges)
                if (edge.FromNode == node) result.Add(edge.ToNode);
            return result;
        }

        private Vector3Int? FindEmptyVoxelNear(VoxelGrid grid, Vector3Int center, int maxRadius = 100)
        {
            var bfsQueue = new Queue<Vector3Int>();
            var visited  = new HashSet<Vector3Int>();

            visited.Add(center);
            foreach (var dir in Directions)
            {
                var neighbor = new Vector3Int(center.X + dir.X, center.Y + dir.Y, center.Z + dir.Z);
                visited.Add(neighbor);
                bfsQueue.Enqueue(neighbor);
            }

            while (bfsQueue.Count > 0)
            {
                var pos = bfsQueue.Dequeue();

                if (!grid.IsOccupied(pos))
                    return pos;

                foreach (var dir in Directions)
                {
                    var next = new Vector3Int(pos.X + dir.X, pos.Y + dir.Y, pos.Z + dir.Z);
                    int manhattan = Math.Abs(next.X - center.X)
                                  + Math.Abs(next.Y - center.Y)
                                  + Math.Abs(next.Z - center.Z);
                    if (manhattan <= maxRadius && !visited.Contains(next))
                    {
                        visited.Add(next);
                        bfsQueue.Enqueue(next);
                    }
                }
            }

            return null;
        }
    }
}
