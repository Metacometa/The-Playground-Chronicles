using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardInstaller : MonoInstaller
    {
        [SerializeField] private Tilemap tilemap;

        public override void InstallBindings()
        {
            Container.Bind<Tilemap>().FromInstance(tilemap).AsSingle();
            Container.Bind<BoardMap>().FromMethod(CreateBoard).AsSingle();
        }

        private BoardMap CreateBoard(InjectContext context)
        {
            return new BoardMap(
                tilemap.cellBounds.size.x,
                tilemap.cellBounds.size.y
            );
        }
    }
}
