using JRPG.Features.Player;
using JRPG.Systems;
using Zenject;

namespace JRPG.Infrastrucre.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<Movement>().AsSingle();
            Container.Bind<InputManager>().AsSingle();
        }
    }
}
