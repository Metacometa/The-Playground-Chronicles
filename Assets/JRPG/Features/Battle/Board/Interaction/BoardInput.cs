using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardInput : MonoBehaviour
    {
        public event Action<BoardCellSelection> CellSelected;

        [Inject] private Camera _camera;
        [Inject] private BoardContext _context;
        [Inject] private BoardCoordinateMapper _boardCoordinateMapper;

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
                Vector3 mouseWorldPosition = _camera.ScreenToWorldPoint(mouseScreenPosition);
                mouseWorldPosition.z = 0f;

                Vector3Int tilePosition = _boardCoordinateMapper.WorldToTile(mouseWorldPosition);
                Vector2Int boardPosition = _boardCoordinateMapper.WorldToBoard(mouseWorldPosition);

                if (_context.Tilemap.HasTile(tilePosition))
                {
                    BoardCellSelection boardCellSelection = new BoardCellSelection(tilePosition, boardPosition);
                    CellSelected?.Invoke(boardCellSelection);
                }
            }
        }
    }
}