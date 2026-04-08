using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardBounds
    {
        public int Width { get; }
        public int Height { get; }

        public BoardBounds(int width, int height)
        {
            Width = width; 
            Height = height;
        }
    }
}