using JRPG.Features.Dialogue;
using UnityEngine;
using Zenject;

namespace JRPG.Infrastructure.Installers
{
    public class DialogueInstaller : MonoInstaller
    {
        [SerializeField] private DialogueView view;

        public override void InstallBindings()
        {
            Container.Bind<DialogueView>().AsSingle();
        }
    }
}
