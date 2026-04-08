using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardContext
    {
        public Tilemap Tilemap { get; }
        public BoardBounds Bounds { get; }
        
        public Vector3Int Origin {get; }

        public BoardContext(Tilemap tilemap)
        {
            tilemap.CompressBounds();
            
            Tilemap = tilemap;
            Origin = Tilemap.cellBounds.position;

            Bounds = new BoardBounds(
                tilemap.cellBounds.size.x,
                tilemap.cellBounds.size.y
            );
        }
    }
}