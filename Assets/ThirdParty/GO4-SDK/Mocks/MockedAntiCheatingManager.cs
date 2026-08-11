using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace GO4.SDK.Mocks
{
    public class MockedAntiCheatingManager : MonoBehaviour, IAntiCheatingManager
    {
        public void Init(Func<ObscuredInt> getScoreFunc, Func<ObscuredFloat> getTimeLeftFunc, Func<ObscuredInt> getPlayerLivesFunc)
        {
            Debug.Log("GO4SDK: AntiCheatingManager initialized");
        }

        public void EndGame(ObscuredInt score)
        {
            Debug.Log($"GO4SDK: Score sent: {score}");
        }
    }
}