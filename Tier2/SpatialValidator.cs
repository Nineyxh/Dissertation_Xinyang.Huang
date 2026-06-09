using System.Collections.Generic;

namespace PCGEngine.Tier2
{
    public static class SpatialValidator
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

        public static (bool IsPhysicallySolvable, int PhysicalPathLength) Validate(
            VoxelGrid grid, Vector3Int startPos, Vector3Int goalPos)
        {
            if (!grid.IsOccupied(startPos) || !grid.IsOccupied(goalPos))
                return (false, -1);

            if (startPos.Equals(goalPos))
                return (true, 0);

            var queue   = new Queue<(Vector3Int pos, int dist)>();
            var visited = new HashSet<Vector3Int>();

            queue.Enqueue((startPos, 0));
            visited.Add(startPos);

            while (queue.Count > 0)
            {
                var (current, dist) = queue.Dequeue();

                foreach (var dir in Directions)
                {
                    var next = new Vector3Int(current.X + dir.X, current.Y + dir.Y, current.Z + dir.Z);

                    if (visited.Contains(next) || !grid.IsOccupied(next))
                        continue;

                    if (next.Equals(goalPos))
                        return (true, dist + 1);

                    visited.Add(next);
                    queue.Enqueue((next, dist + 1));
                }
            }

            return (false, -1);
        }
    }
}
