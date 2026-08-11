using System;
using CodeStage.AntiCheat.ObscuredTypes;

namespace GO4.SDK
{
    public interface IAntiCheatingManager
    {
        public void Init(Func<ObscuredInt> getScore, Func<ObscuredFloat> getTime, Func<ObscuredInt> getLives);

        public void EndGame(ObscuredInt score);
    }
}