#if !GO4_CORE_APP
using GO4.SDK.Mocks;
#endif
using Zenject;

namespace GO4.SDK
{
    public class GO4ContextInstaller : MonoInstaller<GO4ContextInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<GO4SDK>().AsSingle().NonLazy();

#if !GO4_CORE_APP
            Container.BindInterfacesAndSelfTo<MockedAntiCheatingManager>().FromComponentInHierarchy().AsSingle();
            Container.BindInterfacesAndSelfTo<MockedConfigProvider>().FromComponentInHierarchy().AsSingle();
#endif
        }
    }
}