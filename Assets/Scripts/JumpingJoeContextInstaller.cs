using Zenject;

namespace Games.JumpingJoe
{
    public class JumpingJoeContextInstaller : MonoInstaller<JumpingJoeContextInstaller>
    {
        public override void InstallBindings()
        {
#if !GO4_CORE_APP
            SignalBusInstaller.Install(Container);
#endif
        }
    }
}