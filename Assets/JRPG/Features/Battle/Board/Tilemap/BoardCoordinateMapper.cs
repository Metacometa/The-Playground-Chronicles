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

        public Vector3Int BoardToTile(Vector2Int boardPosition)
        {
            int x = boardPosition.x + _context.Origin.x;
            int y = boardPosition.y + _context.Origin.y;

            return new Vector3Int(x, y);
        }

        public Vector3 BoardToCellCenterWorld(Vector2Int boardPosition)
        {
            Vector3Int tilePosition = BoardToTile(boardPosition);
            return TileToCellCenterWorld(tilePosition);
        }

        public Vector3 TileToCellCenterWorld(Vector3Int tilePosition)
        {
            Vector3 centerWorldPosition = _context.Tilemap.GetCellCenterWorld(tilePosition);
            return centerWorldPosition;
        }
    }
}