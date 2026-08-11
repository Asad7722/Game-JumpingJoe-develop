using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace GO4.SDK
{
    public class MobileTouchOnlyModule : StandaloneInputModule
    {
        [Inject] private GO4SDK _sdk;

        public override void Process()
        {
#if UNITY_EDITOR
            base.Process();
            return;
#endif
            
            if (_sdk.IsMobile)
            {
                foreach (var touch in Input.touches)
                {
                    var pointerData = GetTouchPointerEventData(touch, out bool pressed, out bool released);
                    ProcessTouchPress(pointerData, pressed, released);
                    ProcessMove(pointerData);
                    ProcessDrag(pointerData);
                }
            }
            else
            {
                base.Process();
            }
        }
    }
}