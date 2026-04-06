using System;

namespace JRPG.Features.Battle.Board
{
    public class BoardMap
    {
        private readonly BoardCell[,] _map;

        public int Width { get; }
        public int Height { get; }

        public BoardMap(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public BoardCell GetCell(int x, int y)
        {
            if (!HasCell(x, y))
                throw new ArgumentOutOfRangeException("Cell indices out of range");

            return _map[x, y];
        }

        public bool HasCell(int x, int y)
        {
            return 0 <= x && x < Width &&
                   0 <= y && y < Height;
        }
    }
}