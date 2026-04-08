using System;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardMap : IInitializable
    {
        private BoardCell[,] _map;

        [Inject] private readonly BoardContext _context;

        public void Initialize()
        {
            _map = new BoardCell[_context.Bounds.Width, _context.Bounds.Height];
        }

        public BoardCell GetCell(Vector2Int index)
        {
            return GetCell(index.x, index.y);
        }

        public BoardCell GetCell(int x, int y)
        {
            if (!HasCell(x, y))
                throw new ArgumentOutOfRangeException("Cell indices out of range");

            return _map[x, y];
        }

        public bool HasCell(int x, int y)
        {
            return 0 <= x && x < _context.Bounds.Width &&
                   0 <= y && y < _context.Bounds.Height;
        }
    }
}