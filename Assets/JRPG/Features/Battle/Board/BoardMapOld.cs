using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardMapOld : MonoBehaviour
    {
        private Tilemap Tilemap => tilemap;

        public int Width { get; private set; }
        public int Height { get; private set; } 

        [SerializeField] private Tilemap tilemap;
        [SerializeField] private BoardInput boardInteraction;

        private int [,] _cells;
        private Vector3Int? _chosenPosition = null;
        private Color _oldColor;

        private void Awake()
        {
            Width = tilemap.cellBounds.xMax - tilemap.cellBounds.xMin;
            Height = tilemap.cellBounds.yMax - tilemap.cellBounds.yMin;

            _cells = new int[Width, Height];

            // boardInteraction.CellChosen += ChooseCell;         
        }

        private void ChooseCell(Vector3Int position)
        {
            if (_chosenPosition.HasValue)
            {
                tilemap.RemoveTileFlags(_chosenPosition.Value, TileFlags.LockColor);
                tilemap.SetColor((Vector3Int)_chosenPosition, _oldColor);
            }

            tilemap.RemoveTileFlags(position, TileFlags.LockColor);

            _oldColor = tilemap.GetColor(position);
            _chosenPosition = position;

            tilemap.SetColor(position, Color.red);
        }
    }
}