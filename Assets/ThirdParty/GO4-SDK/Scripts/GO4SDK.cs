using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using Zenject;

namespace GO4.SDK
{
    public sealed class GO4SDK
    {
        [Inject] private IAntiCheatingManager _antiCheatingManager;
        [Inject] private IConfigProviderBase _configProvider;
        
        public bool IsArcade => _configProvider.IsArcadeMode;
        public bool IsMobile => !_configProvider.IsArcadeMode;

        public void Init(Func<ObscuredInt> getScore, Func<ObscuredFloat> getTime, Func<ObscuredInt> getLives = null)
        {
            InitializeAntiCheating(getScore, getTime, getLives);
        }

        private void InitializeAntiCheating(Func<ObscuredInt> getScore, Func<ObscuredFloat> getTime,
            Func<ObscuredInt> getLives)
        {
            if (getScore == null)
            {
                Debug.LogError(Messages.ScoreNotProvided);
                return;
            }

            if (getTime == null)
            {
                Debug.LogError(Messages.TimeNotProvided);
                return;
            }

            _antiCheatingManager.Init(getScore, getTime, getLives);
        }

        public bool SubmitScore(ObscuredInt score)
        {
            _antiCheatingManager.EndGame(score);

#if !GO4_CORE_APP
            return false;
#endif
            return true;
        }
    }
}