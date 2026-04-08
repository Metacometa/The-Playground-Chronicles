using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardCellSelection
    {
        public Vector3Int TilePosition { get; }
        public Vector2Int BoardPosition { get; }

        public BoardCellSelection(Vector3Int tilePosition, Vector2Int boardPosition)
        {
            BoardPosition = boardPosition;
            TilePosition = tilePosition;
        }
    }
}