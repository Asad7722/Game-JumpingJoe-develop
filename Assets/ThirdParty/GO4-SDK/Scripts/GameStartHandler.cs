using GO4.SDK.Signals;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace GO4.SDK
{
    public class GameStartHandler : MonoBehaviour
    {
        [SerializeField] private GameObject _sceneRoot;
        [SerializeField] private RenderPipelineAsset _renderPipelineAsset;

        [Inject] private SignalBus _signalBus;
        
        private RenderPipelineAsset _cachedRenderPipeline;

        private void Awake()
        {
#if !GO4_CORE_APP
            return;
#endif
            _sceneRoot.SetActive(false);

            _cachedRenderPipeline = GraphicsSettings.currentRenderPipeline;
            GraphicsSettings.defaultRenderPipeline = _renderPipelineAsset;
            QualitySettings.renderPipeline = _renderPipelineAsset;
            
            _signalBus.Subscribe<OnGameStart>(StartGame);
        }

        private void StartGame()
        {
            _sceneRoot.SetActive(true);
            _signalBus.Unsubscribe<OnGameStart>(StartGame);
        }

        private void OnDestroy()
        {
            if (_cachedRenderPipeline == null) 
                return;
            
            GraphicsSettings.defaultRenderPipeline = _cachedRenderPipeline;
            QualitySettings.renderPipeline = _cachedRenderPipeline;
        }
    }
}