using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardCoordinateMapper
    {
        [Inject] private BoardContext _context;

        public Vector3Int WorldToTile(Vector3 worldPosition)
        {
            return _context.Tilemap.WorldToCell(worldPosition);
        }

        public Vector2Int WorldToBoard(Vector3 worldPosition)
        {
            Vector3Int tilePosition = WorldToTile(worldPosition);
            return TileToBoard(tilePosition);
        }

        public Vector2Int TileToBoard(Vector3Int tilePosition)
        {
            int x = tilePosition.x - _context.Origin.x;
            int y = tilePosition.y - _context.Origin.y;

            return new Vector2Int(x, y);
        }
    }
}