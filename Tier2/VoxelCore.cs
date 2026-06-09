using System;
using System.Collections.Generic;
using PCGEngine.Tier1;

namespace PCGEngine.Tier2
{
    public struct Vector3Int : IEquatable<Vector3Int>
    {
        public int X, Y, Z;

        public Vector3Int(int x, int y, int z) { X = x; Y = y; Z = z; }

        public bool Equals(Vector3Int other) => X == other.X && Y == other.Y && Z == other.Z;
        public override bool Equals(object? obj) => obj is Vector3Int other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y, Z);
        public override string ToString() => $"({X}, {Y}, {Z})";
    }

    public class VoxelGrid
    {
        private readonly Dictionary<Vector3Int, MissionNode> _grid = new Dictionary<Vector3Int, MissionNode>();

        public bool IsOccupied(Vector3Int pos) => _grid.ContainsKey(pos);

        public bool TryPlaceNode(MissionNode node, Vector3Int pos)
        {
            if (IsOccupied(pos))
            {
                Console.WriteLine($"[VoxelGrid] COLLISION PREVENTED: {pos} already occupied by {_grid[pos].NodeID}.");
                return false;
            }
            _grid[pos] = node;
            return true;
        }

        public IReadOnlyDictionary<Vector3Int, MissionNode> GetAllOccupiedVoxels() => _grid;
    }
}
