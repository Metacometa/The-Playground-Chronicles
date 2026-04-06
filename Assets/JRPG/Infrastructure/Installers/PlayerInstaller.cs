using JRPG.Core;
using JRPG.Features.Player.Movement;
using JRPG.Features.Player.States;
using JRPG.Systems;
using UnityEngine;
using Zenject;

namespace JRPG.Infrastructure.Installers
{
    public class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private GameObject playerGameObject;
        [SerializeField] private PlayerMovementConfig playerMovementConfig;

        public override void InstallBindings()
        {
            Container.Bind<PlayerMovementConfig>()
                .FromInstance(playerMovementConfig)
                .AsSingle();

            Container.Bind<SpriteRenderer>()
                .FromComponentOn(playerGameObject)
                .AsSingle();
                
            Container.Bind<Animator>()
                .FromComponentOn(playerGameObject)
                .AsSingle();

            Container.Bind<Rigidbody2D>()
                .FromComponentOn(playerGameObject)
                .AsSingle();


            Container.Bind<MovementController>().AsSingle();
            Container.Bind<IMovement>()
                .To<Movement>()
                .AsSingle();

            Container.Bind<StateMachine>().AsSingle();
            Container.Bind<IdleState>().AsSingle();
            Container.Bind<WalkState>().AsSingle();

            Container.Bind<InputManager>()
                .FromNewComponentOnNewGameObject()
                .AsSingle();
        }
    }
}
