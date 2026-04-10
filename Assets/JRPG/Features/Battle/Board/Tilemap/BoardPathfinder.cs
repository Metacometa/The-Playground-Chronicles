using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardPathfinder
    {
        private static readonly List<Vector2Int> _directions = new()
        {
            new Vector2Int(1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(-1, 0),
            new Vector2Int(0, -1)
        };

        public List<Vector2Int> GetBoardPath(BoardMap boardMap, Vector2Int start, Vector2Int target)
        {
            if (!boardMap.HasCell(start) || !boardMap.HasCell(target))
                return null;

            Dictionary<Vector2Int, Vector2Int> cameFrom = new();
            HashSet<Vector2Int> visited = new();
            
            Queue<Vector2Int> queue = new();
            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();

                if (current == target)
                    return ReconstructPath(cameFrom, start, target);

                foreach (Vector2Int dir in _directions)
                {
                    Vector2Int next = current + dir;

                    if (!boardMap.HasCell(next) ||
                        !boardMap.GetCell(next).IsWalkable ||
                        visited.Contains(next))
                        continue;

                    visited.Add(next);
                    cameFrom[next] = current;
                    queue.Enqueue(next);
                }
            }

            return null;
        }

        private List<Vector2Int> ReconstructPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int target)
        {
            List<Vector2Int> path = new();
            Vector2Int current = target;

            while (current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }

            path.Reverse();
            return path;
        }
    }
}