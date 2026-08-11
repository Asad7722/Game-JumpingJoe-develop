using UnityEngine;

namespace GO4.SDK.Mocks
{
    public class MockedConfigProvider : MonoBehaviour, IConfigProviderBase
    {
        [SerializeField] private bool _isArcadeMode;

        public bool IsArcadeMode => _isArcadeMode;
    }
}