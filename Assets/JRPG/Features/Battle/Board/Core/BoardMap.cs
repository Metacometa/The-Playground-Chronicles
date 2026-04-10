using System;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardMap
    {
        private BoardCell[,] _map;

        private BoardContext _context;

        public BoardMap(BoardContext context)
        {
            _context = context;

            _map = new BoardCell[_context.Bounds.Width, _context.Bounds.Height];
            for (int x = 0; x < _context.Bounds.Width; x++)
            {
                for (int y = 0; y < _context.Bounds.Height; y++)
                {
                    _map[x, y] = new BoardCell();
                }
            }
        }

        public BoardCell GetCell(Vector2Int index) => GetCell(index.x, index.y);

        public BoardCell GetCell(int x, int y)
        {
            if (!HasCell(x, y))
                throw new ArgumentOutOfRangeException("Cell indices out of range");

            return _map[x, y];
        }

        public bool HasCell(Vector2Int index) => HasCell(index.x, index.y);

        public bool HasCell(int x, int y)
        {
            return 0 <= x && x < _context.Bounds.Width &&
                   0 <= y && y < _context.Bounds.Height;
        }
    }
}