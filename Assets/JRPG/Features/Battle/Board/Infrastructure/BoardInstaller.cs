using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardInstaller : MonoInstaller
    {
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private Camera _mainCamera;

        public override void InstallBindings()
        {
            Container.Bind<Camera>().FromInstance(_mainCamera).AsSingle();

            Container.Bind<BoardContext>().FromMethod(CreateContext).AsSingle();
            
            Container.Bind<BoardInput>()
                .FromNewComponentOnNewGameObject()
                .AsSingle();

            Container.Bind<BoardCoordinateMapper>().AsSingle();

            Container.BindInterfacesAndSelfTo<BoardMap>().AsSingle();
            Container.BindInterfacesAndSelfTo<BoardSelector>().AsSingle();
        }

        private BoardContext CreateContext(InjectContext context)
        {
            return new BoardContext(tilemap);
        }
    }
}
