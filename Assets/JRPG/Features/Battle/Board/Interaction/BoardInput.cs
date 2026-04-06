using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardInput : MonoBehaviour
    {
        public event Action<Vector2Int> CellChosen;

        [SerializeField] private Camera mainCamera;
        [Inject] private Tilemap _tilemap;

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
                Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
                mouseWorldPosition.z = 0f;

                Vector3Int cellPosition = _tilemap.WorldToCell(mouseWorldPosition);

                if (_tilemap.HasTile(cellPosition))
                    CellChosen?.Invoke((Vector2Int)cellPosition);
            }
        }
    }
}