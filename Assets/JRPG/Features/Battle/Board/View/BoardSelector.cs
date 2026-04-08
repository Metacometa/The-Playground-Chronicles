using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardSelector : IInitializable, IDisposable
    {
        [Inject] private BoardContext _context;
        [Inject] private BoardInput _boardInput; 

        private Vector3Int? _selectedPosition = null;
        private Color _savedColor;

        public void Initialize()
        {
            _boardInput.CellSelected += Select;
        }

        public void Dispose()
        {
            _boardInput.CellSelected -= Select;   
        }

        private void Select(BoardCellSelection selection)
        {
            Deselect();

            _selectedPosition = selection.TilePosition;
            
            _context.Tilemap.RemoveTileFlags(selection.TilePosition, TileFlags.LockColor);
            _savedColor = _context.Tilemap.GetColor((Vector3Int)_selectedPosition);

            _context.Tilemap.SetColor((Vector3Int)_selectedPosition, Color.softRed);
        }

        private void Deselect()
        {
            if (_selectedPosition == null)
                return;

            _context.Tilemap.SetColor((Vector3Int)_selectedPosition, _savedColor);

            _selectedPosition = null;
        }
    }
}